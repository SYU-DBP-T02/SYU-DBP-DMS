using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // 추가

namespace SYU_DBP_DMS_1_1
{
    public partial class FormDormitoryPopup : Form
    {
        private DBClass dbc = new DBClass();
        private bool isEditMode = false;
        private int _dormId = 0;

        public FormDormitoryPopup()
        {
            InitializeComponent();
            dbc.DB_Open();
            cmbGender.SelectedIndex = 0;
        }

        public FormDormitoryPopup(int dormId, string name, string gender, string remark) : this()
        {
            isEditMode = true;
            _dormId = dormId;

            txtName.Text = name;
            cmbGender.SelectedItem = gender;
            txtRemark.Text = remark;

            this.Text = "기숙사동 정보 수정";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("기숙사명을 입력해주세요.");
                return;
            }

            string name = txtName.Text;
            string gender = cmbGender.SelectedItem.ToString();
            string remark = txtRemark.Text;

            try
            {
                if (isEditMode)
                {
                    // [수정] 매개변수화
                    string sql = @"
                        UPDATE Dormitory 
                        SET Name = :name, Gender = :gender, Remark = :remark, UpdatedAt = SYSDATE 
                        WHERE DormitoryId = :id";

                    OracleParameter[] parameters = {
                        new OracleParameter("name", name),
                        new OracleParameter("gender", gender),
                        new OracleParameter("remark", remark),
                        new OracleParameter("id", _dormId)
                    };
                    dbc.DB_ExecuteNonQuery(sql, parameters);
                }
                else
                {
                    // [수정] ID 채번
                    string idSql = "SELECT NVL(MAX(DormitoryId), 0) + 1 FROM Dormitory";
                    DataTable dt = dbc.DB_ExecuteReader(idSql);
                    int newId = Convert.ToInt32(dt.Rows[0][0]);

                    // [수정] INSERT 매개변수화
                    string sql = @"
                        INSERT INTO Dormitory (DormitoryId, Name, Gender, Remark, CreatedAt) 
                        VALUES (:id, :name, :gender, :remark, SYSDATE)";

                    OracleParameter[] parameters = {
                        new OracleParameter("id", newId),
                        new OracleParameter("name", name),
                        new OracleParameter("gender", gender),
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