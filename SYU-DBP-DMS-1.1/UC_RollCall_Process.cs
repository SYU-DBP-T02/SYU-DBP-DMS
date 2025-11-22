using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
    public partial class UC_RollCall_Process : UserControl
    {
        private DBClass dbc;

        public UC_RollCall_Process()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            if (this.dbc != null)
            {
                cmbDormitory.DisplayMember = "Name";
                cmbDormitory.ValueMember = "DormitoryId";
                cmbDormitory.DataSource = new DataView(this.dbc.DormitoryTable);
            }
        }

        // [점호 명단 불러오기] 버튼
        private void btnLoadList_Click(object sender, EventArgs e)
        {
            if (cmbDormitory.SelectedValue == null) return;

            string dormId = cmbDormitory.SelectedValue.ToString();
            DateTime date = dtpDate.Value.Date;

            gridRollCall.Rows.Clear();

            // 1. 해당 기숙사의 현재 거주자(RoomAssignment) + 학생 정보 조회
            var residentQuery = from ra in dbc.RoomAssignmentTable.AsEnumerable()
                                join str in dbc.StudentTermResidencyTable.AsEnumerable() on ra.Field<long>("StudentTermResidencyId") equals str.Field<long>("StudentTermResidencyId")
                                join s in dbc.StudentTable.AsEnumerable() on str.Field<long>("StudentId") equals s.Field<long>("StudentId")
                                join r in dbc.RoomTable.AsEnumerable() on ra.Field<long>("RoomId") equals r.Field<long>("RoomId")
                                where r.Field<long>("DormitoryId") == long.Parse(dormId) && ra.IsNull("ReleasedOn")
                                orderby r.Field<string>("RoomNo")
                                select new
                                {
                                    StudentId = s.Field<long>("StudentId"),
                                    Name = s.Field<string>("Name"),
                                    RoomNo = r.Field<string>("RoomNo")
                                };

            // 2. 그리드 채우기
            foreach (var resident in residentQuery)
            {
                int rowIdx = gridRollCall.Rows.Add();
                DataGridViewRow row = gridRollCall.Rows[rowIdx];

                row.Cells["colRoomNo"].Value = resident.RoomNo;
                row.Cells["colName"].Value = resident.Name;
                row.Cells["colStudentId"].Value = resident.StudentId; // 숨김 컬럼

                // 3. 상태 결정 로직 (우선순위: Attendance > DailyLeave > Default)
                string status = "출석"; // 기본값
                string memo = "";

                // A. 이미 저장된 점호 결과가 있는지 확인
                DataRow[] attRows = dbc.AttendanceTable.Select($"StudentId = {resident.StudentId} AND TargetDate = '{date:yyyy-MM-dd}'");
                if (attRows.Length > 0)
                {
                    status = attRows[0]["Status"].ToString();
                    memo = attRows[0]["Memo"].ToString();
                }
                else
                {
                    // B. 없다면 외박/면제 신청 내역 확인 (자동 반영)
                    DataRow[] leaveRows = dbc.DailyLeaveExemptionTable.Select($"StudentId = {resident.StudentId} AND TargetDate = '{date:yyyy-MM-dd}'");
                    if (leaveRows.Length > 0)
                    {
                        status = leaveRows[0]["Type"].ToString(); // '외박' or '면제'
                        memo = "신청 내역 자동 반영";
                    }
                }

                row.Cells["colStatus"].Value = status;
                row.Cells["colMemo"].Value = memo;
            }
        }

        // [점호 결과 저장] 버튼
        private void btnSave_Click(object sender, EventArgs e)
        {
            DateTime date = dtpDate.Value.Date;
            int updateCount = 0;

            try
            {
                foreach (DataGridViewRow row in gridRollCall.Rows)
                {
                    if (row.IsNewRow) continue;

                    long studentId = Convert.ToInt64(row.Cells["colStudentId"].Value);
                    string status = row.Cells["colStatus"].Value?.ToString();
                    string memo = row.Cells["colMemo"].Value?.ToString();

                    // 기존 레코드 찾기 (Upsert 로직)
                    DataRow[] existRows = dbc.AttendanceTable.Select($"StudentId = {studentId} AND TargetDate = '{date:yyyy-MM-dd}'");

                    if (existRows.Length > 0)
                    {
                        // Update
                        existRows[0]["Status"] = status;
                        existRows[0]["Memo"] = memo;
                        existRows[0]["UpdatedAt"] = DateTime.Now;
                    }
                    else
                    {
                        // Insert
                        DataRow newRow = dbc.AttendanceTable.NewRow();
                        newRow["StudentId"] = studentId;
                        newRow["TargetDate"] = date;
                        newRow["Status"] = status;
                        newRow["Memo"] = memo;
                        dbc.AttendanceTable.Rows.Add(newRow);
                    }
                    updateCount++;
                }

                if (dbc.UpdateChanges("Attendance"))
                {
                    MessageBox.Show($"{updateCount}명의 점호 결과가 저장되었습니다.");
                }
                else
                {
                    MessageBox.Show("저장 실패");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("오류: " + ex.Message);
            }
        }
    }
}