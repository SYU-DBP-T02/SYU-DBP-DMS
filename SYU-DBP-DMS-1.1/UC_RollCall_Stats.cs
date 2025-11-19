using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
    public partial class UC_RollCall_Stats : UserControl
    {
        private DBClass dbc;

        public UC_RollCall_Stats()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dbc == null) return;

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;
            string searchName = txtSearchName.Text.Trim();

            // Join Query: Attendance + Student + Room
            // (Room 정보는 Attendance에 없으므로 Student -> StudentTermResidency -> RoomAssignment -> Room 경로로 추적하거나,
            // 단순화를 위해 학생 이름과 상태만 조회할 수 있습니다. 여기서는 정확성을 위해 이름과 날짜 위주로 조회합니다.)

            var query = from att in dbc.AttendanceTable.AsEnumerable()
                        join s in dbc.StudentTable.AsEnumerable() on att.Field<long>("StudentId") equals s.Field<long>("StudentId")
                        where att.Field<DateTime>("TargetDate") >= fromDate
                           && att.Field<DateTime>("TargetDate") <= toDate
                        select new
                        {
                            Date = att.Field<DateTime>("TargetDate").ToShortDateString(),
                            Name = s.Field<string>("Name"),
                            StudentNo = s.Field<string>("StudentNo"),
                            Status = att.Field<string>("Status"),
                            Memo = att.Field<string>("Memo")
                        };

            // 이름 검색 필터링
            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(x => x.Name.Contains(searchName));
            }

            // 결과 바인딩
            gridStats.DataSource = query.ToList();

            // '미귀가' 상태인 행 빨간색 강조
            foreach (DataGridViewRow row in gridStats.Rows)
            {
                if (row.Cells["Status"].Value?.ToString() == "미귀가")
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.MistyRose;
                }
            }
        }
    }
}