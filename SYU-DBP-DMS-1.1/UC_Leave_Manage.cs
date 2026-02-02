using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // 추가

namespace SYU_DBP_DMS_1_1
{
    public partial class UC_Leave_Manage : UserControl
    {
        private DBClass dbc;
        private long selectedStudentId = -1;

        public UC_Leave_Manage()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            if (this.dbc != null)
            {
                LoadDormitoryCombo();
            }
        }

        private void LoadDormitoryCombo()
        {
            try
            {
                string sql = "SELECT DormitoryId, Name FROM Dormitory ORDER BY Name";
                DataTable dt = dbc.DB_ExecuteReader(sql);

                cmbDormitory.DisplayMember = "Name";
                cmbDormitory.ValueMember = "DormitoryId";
                cmbDormitory.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("기숙사 목록 로드 실패: " + ex.Message);
            }
        }

        private void cmbDormitory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDormitory.SelectedValue != null)
            {
                if (long.TryParse(cmbDormitory.SelectedValue.ToString(), out long dormId))
                {
                    LoadStudentList(dormId);
                }
            }
        }

        private void LoadStudentList(long dormId)
        {
            try
            {
                // [수정] 매개변수화 SELECT
                string sql = @"
                    SELECT DISTINCT S.StudentId, S.Name, S.StudentNo, R.RoomNo, S.Department
                    FROM Student S
                    JOIN StudentTermResidency STR ON S.StudentId = STR.StudentId
                    JOIN RoomAssignment RA ON STR.StudentTermResidencyId = RA.StudentTermResidencyId
                    JOIN Room R ON RA.RoomId = R.RoomId
                    WHERE RA.DormitoryId = :dormId 
                      AND RA.ReleasedOn IS NULL 
                      AND S.IsDeleted = 0
                    ORDER BY R.RoomNo ASC, S.Name ASC";

                DataTable dt = dbc.DB_ExecuteReader(sql, new OracleParameter[] { new OracleParameter("dormId", dormId) });
                gridStudents.DataSource = dt;

                if (gridStudents.Columns.Contains("StudentId")) gridStudents.Columns["StudentId"].Visible = false;

                if (gridStudents.Columns.Contains("StudentNo")) gridStudents.Columns["StudentNo"].HeaderText = "학번";
                if (gridStudents.Columns.Contains("Name")) gridStudents.Columns["Name"].HeaderText = "이름";
                if (gridStudents.Columns.Contains("RoomNo")) gridStudents.Columns["RoomNo"].HeaderText = "호실";
                if (gridStudents.Columns.Contains("Department")) gridStudents.Columns["Department"].HeaderText = "학과";
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 목록 조회 실패: " + ex.Message);
            }
        }

        private void gridStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = gridStudents.Rows[e.RowIndex];
                selectedStudentId = Convert.ToInt64(row.Cells["StudentId"].Value);
                string name = row.Cells["Name"].Value.ToString();
                string room = row.Cells["RoomNo"].Value.ToString();

                lblSelectedStudent.Text = $"선택된 학생: {name} ({room}호)";
                LoadLeaveHistory(selectedStudentId);
            }
        }

        private void LoadLeaveHistory(long studentId)
        {
            gridLeaveHistory.Rows.Clear();
            if (studentId == -1) return;

            try
            {
                // [수정] 매개변수화
                string sql = @"
                    SELECT DailyLeaveExemptionId, TargetDate, Type, Reason 
                    FROM DailyLeaveExemption 
                    WHERE StudentId = :studentId 
                    ORDER BY TargetDate DESC";

                DataTable dt = dbc.DB_ExecuteReader(sql, new OracleParameter[] { new OracleParameter("studentId", studentId) });

                foreach (DataRow row in dt.Rows)
                {
                    int idx = gridLeaveHistory.Rows.Add();
                    gridLeaveHistory.Rows[idx].Cells["colLeaveId"].Value = row["DailyLeaveExemptionId"];
                    gridLeaveHistory.Rows[idx].Cells["colTargetDate"].Value = Convert.ToDateTime(row["TargetDate"]).ToString("yyyy-MM-dd");
                    gridLeaveHistory.Rows[idx].Cells["colType"].Value = row["Type"];
                    gridLeaveHistory.Rows[idx].Cells["colReason"].Value = row["Reason"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("내역 조회 실패: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1) { MessageBox.Show("학생을 선택해주세요."); return; }
            if (cmbType.SelectedItem == null) { MessageBox.Show("구분을 선택해주세요."); return; }

            DateTime targetDate = dtpTargetDate.Value.Date;
            string type = cmbType.SelectedItem.ToString();
            string reason = txtReason.Text.Trim();

            try
            {
                // [수정] 매개변수화 (중복 체크)
                string checkSql = "SELECT COUNT(*) FROM DailyLeaveExemption WHERE StudentId=:studentId AND TargetDate=:targetDate";
                OracleParameter[] pCheck = {
                    new OracleParameter("studentId", selectedStudentId),
                    new OracleParameter("targetDate", OracleDbType.Date) { Value = targetDate }
                };

                DataTable dtCheck = dbc.DB_ExecuteReader(checkSql, pCheck);
                if (Convert.ToInt32(dtCheck.Rows[0][0]) > 0)
                {
                    MessageBox.Show("이미 해당 날짜에 신청 내역이 있습니다.");
                    return;
                }

                // ID 채번
                string idSql = "SELECT NVL(MAX(DailyLeaveExemptionId), 0) + 1 FROM DailyLeaveExemption";
                DataTable dtId = dbc.DB_ExecuteReader(idSql);
                long newId = Convert.ToInt64(dtId.Rows[0][0]);

                // [수정] 매개변수화 INSERT
                string insertSql = @"
                    INSERT INTO DailyLeaveExemption (DailyLeaveExemptionId, StudentId, TargetDate, Type, Reason, CreatedAt)
                    VALUES (:id, :studentId, :targetDate, :type, :reason, SYSDATE)";

                OracleParameter[] pInsert = {
                    new OracleParameter("id", newId),
                    new OracleParameter("studentId", selectedStudentId),
                    new OracleParameter("targetDate", OracleDbType.Date) { Value = targetDate },
                    new OracleParameter("type", type),
                    new OracleParameter("reason", reason)
                };

                dbc.DB_ExecuteNonQuery(insertSql, pInsert);
                MessageBox.Show("신청 완료");

                txtReason.Text = "";
                LoadLeaveHistory(selectedStudentId);
            }
            catch (Exception ex) { MessageBox.Show("저장 오류: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridLeaveHistory.CurrentRow == null) return;

            if (MessageBox.Show("삭제하시겠습니까?", "확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    long id = Convert.ToInt64(gridLeaveHistory.CurrentRow.Cells["colLeaveId"].Value);
                    // [수정] 매개변수화 DELETE
                    string sql = "DELETE FROM DailyLeaveExemption WHERE DailyLeaveExemptionId = :id";
                    dbc.DB_ExecuteNonQuery(sql, new OracleParameter[] { new OracleParameter("id", id) });

                    MessageBox.Show("삭제되었습니다.");
                    LoadLeaveHistory(selectedStudentId);
                }
                catch (Exception ex) { MessageBox.Show("삭제 오류: " + ex.Message); }
            }
        }
        public void RefreshData()
        {
            if (cmbDormitory.SelectedValue != null && long.TryParse(cmbDormitory.SelectedValue.ToString(), out long dormId))
            {
                LoadStudentList(dormId);
            }
        }
    }
}