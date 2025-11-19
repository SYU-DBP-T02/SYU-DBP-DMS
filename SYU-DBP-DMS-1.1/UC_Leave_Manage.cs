using System;
using System.Data;
using System.Drawing.Imaging;
using System.Windows.Forms;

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
                // 전체 학생 로드
                gridStudents.DataSource = this.dbc.StudentTable;
                // 우측 신청 내역 그리드 초기화 (빈 상태)
                LoadLeaveHistory(-1);
            }
        }

        // 학생 선택 시 신청 내역 로드
        private void gridStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedStudentId = Convert.ToInt64(gridStudents.Rows[e.RowIndex].Cells["StudentId"].Value);
                lblSelectedStudent.Text = $"선택된 학생: {gridStudents.Rows[e.RowIndex].Cells["Name"].Value}";
                LoadLeaveHistory(selectedStudentId);
            }
        }

        private void LoadLeaveHistory(long studentId)
        {
            if (this.dbc.DailyLeaveExemptionTable != null)
            {
                this.dbc.DailyLeaveExemptionTable.DefaultView.RowFilter = $"StudentId = {studentId}";
                gridLeaveHistory.DataSource = this.dbc.DailyLeaveExemptionTable.DefaultView;

                // 컬럼 숨김 처리
                if (gridLeaveHistory.Columns.Contains("StudentId")) gridLeaveHistory.Columns["StudentId"].Visible = false;
                if (gridLeaveHistory.Columns.Contains("CreatedAt")) gridLeaveHistory.Columns["CreatedAt"].Visible = false;
                if (gridLeaveHistory.Columns.Contains("UpdatedAt")) gridLeaveHistory.Columns["UpdatedAt"].Visible = false;
            }
        }

        // [추가] 버튼
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                MessageBox.Show("학생을 먼저 선택해주세요.");
                return;
            }

            try
            {
                // 날짜와 타입 가져오기
                DateTime targetDate = dtpTargetDate.Value.Date;
                string type = cmbType.SelectedItem.ToString(); // 외박, 면제
                string reason = txtReason.Text;

                // 중복 체크
                DataRow[] exist = dbc.DailyLeaveExemptionTable.Select($"StudentId = {selectedStudentId} AND TargetDate = '{targetDate:yyyy-MM-dd}'");
                if (exist.Length > 0)
                {
                    MessageBox.Show("해당 날짜에 이미 신청 내역이 존재합니다.");
                    return;
                }

                DataRow newRow = dbc.DailyLeaveExemptionTable.NewRow();
                newRow["StudentId"] = selectedStudentId;
                newRow["TargetDate"] = targetDate;
                newRow["Type"] = type;
                newRow["Reason"] = reason;
                // newRow["DailyLeaveExemptionId"] = ... (DB 시퀀스 사용 가정)

                dbc.DailyLeaveExemptionTable.Rows.Add(newRow);

                if (dbc.UpdateChanges("DailyLeaveExemption"))
                {
                    MessageBox.Show("신청 완료");
                    txtReason.Text = "";
                }
                else
                {
                    MessageBox.Show("DB 저장 실패");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("오류: " + ex.Message);
            }
        }

        // [삭제] 버튼
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridLeaveHistory.CurrentRow != null)
            {
                if (MessageBox.Show("선택한 내역을 삭제하시겠습니까?", "삭제", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    gridLeaveHistory.Rows.Remove(gridLeaveHistory.CurrentRow);
                    dbc.UpdateChanges("DailyLeaveExemption");
                }
            }
        }
    }
}