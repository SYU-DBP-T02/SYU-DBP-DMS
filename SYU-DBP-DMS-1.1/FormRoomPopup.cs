using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // 파라미터 사용을 위해 추가

namespace SYU_DBP_DMS_1_1
{
    public partial class FormRoomPopup : Form
    {
        private DBClass dbc = new DBClass();
        private bool isEditMode = false;
        private long _roomId = 0;

        public FormRoomPopup()
        {
            InitializeComponent();
            dbc.DB_Open();
            LoadDormCombo();
            numCapacity.Value = 2;
        }

        public FormRoomPopup(long roomId, long dormId, string roomNo, int capacity, string remark) : this()
        {
            isEditMode = true;
            _roomId = roomId;

            cmbDormitory.SelectedValue = dormId;
            txtRoomNo.Text = roomNo;
            numCapacity.Value = capacity;
            txtRemark.Text = remark;

            this.Text = "호실 정보 수정";
        }

        private void LoadDormCombo()
        {
            // 단순 조회는 파라미터 불필요
            DataTable dt = dbc.DB_ExecuteReader("SELECT DormitoryId, Name FROM Dormitory ORDER BY Name");
            cmbDormitory.DisplayMember = "Name";
            cmbDormitory.ValueMember = "DormitoryId";
            cmbDormitory.DataSource = dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbDormitory.SelectedValue == null || string.IsNullOrEmpty(txtRoomNo.Text))
            {
                MessageBox.Show("기숙사동과 호실번호는 필수입니다.");
                return;
            }

            long dormId = Convert.ToInt64(cmbDormitory.SelectedValue);
            string roomNo = txtRoomNo.Text;
            int capacity = (int)numCapacity.Value;
            string remark = txtRemark.Text;

            try
            {
                if (isEditMode)
                {
                    // [수정] 매개변수화 쿼리 적용
                    string sql = @"
                        UPDATE Room 
                        SET DormitoryId = :dormId, RoomNo = :roomNo, Capacity = :capacity, Remark = :remark, UpdatedAt = SYSDATE 
                        WHERE RoomId = :roomId";

                    OracleParameter[] parameters = {
                        new OracleParameter("dormId", dormId),
                        new OracleParameter("roomNo", roomNo),
                        new OracleParameter("capacity", capacity),
                        new OracleParameter("remark", remark),
                        new OracleParameter("roomId", _roomId)
                    };

                    dbc.DB_ExecuteNonQuery(sql, parameters);
                }
                else
                {
                    // ID 채번 (시퀀스 미사용 조건 -> MAX+1 유지)
                    string idSql = "SELECT NVL(MAX(RoomId), 0) + 1 FROM Room";
                    DataTable dt = dbc.DB_ExecuteReader(idSql);
                    long newId = Convert.ToInt64(dt.Rows[0][0]);

                    // [수정] 매개변수화 쿼리 적용
                    string sql = @"
                        INSERT INTO Room (RoomId, DormitoryId, RoomNo, Capacity, Remark, CreatedAt) 
                        VALUES (:roomId, :dormId, :roomNo, :capacity, :remark, SYSDATE)";

                    OracleParameter[] parameters = {
                        new OracleParameter("roomId", newId),
                        new OracleParameter("dormId", dormId),
                        new OracleParameter("roomNo", roomNo),
                        new OracleParameter("capacity", capacity),
                        new OracleParameter("remark", remark)
                    };

                    dbc.DB_ExecuteNonQuery(sql, parameters);
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("저장 오류: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}