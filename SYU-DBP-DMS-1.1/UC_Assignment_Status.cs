using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
    public partial class UC_Assignment_Status : UserControl
    {
        private DBClass dbc;

        public UC_Assignment_Status()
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

        private void cmbDormitory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDormitory.SelectedValue != null)
            {
                LoadStatusCards(cmbDormitory.SelectedValue.ToString());
            }
        }

        private void LoadStatusCards(string dormId)
        {
            flowStatusPanel.Controls.Clear();
            flowStatusPanel.SuspendLayout();

            DataRow[] rooms = dbc.RoomTable.Select($"DormitoryId = {dormId}", "RoomNo ASC");
            string today = DateTime.Now.ToString("yyyy-MM-dd"); // 오늘 날짜 기준

            foreach (DataRow room in rooms)
            {
                string roomId = room["RoomId"].ToString();
                string roomNo = room["RoomNo"].ToString();
                int capacity = Convert.ToInt32(room["Capacity"]);

                // ★ 복합 쿼리 (LINQ)
                // 학생 정보 + 금일 외박 신청(DailyLeaveExemption) + 금일 점호(Attendance)
                // (DBClass의 DataSet이 모두 로드되어 있다고 가정)

                var query = from ra in dbc.RoomAssignmentTable.AsEnumerable()
                            join str in dbc.StudentTermResidencyTable.AsEnumerable() on ra.Field<long>("StudentTermResidencyId") equals str.Field<long>("StudentTermResidencyId")
                            join s in dbc.StudentTable.AsEnumerable() on str.Field<long>("StudentId") equals s.Field<long>("StudentId")
                            // Left Join 외박
                            join dle in dbc.DailyLeaveExemptionTable.AsEnumerable()
                                on new { Id = s.Field<long>("StudentId"), Date = DateTime.Parse(today) }
                                equals new { Id = dle.Field<long>("StudentId"), Date = dle.Field<DateTime>("TargetDate") } into dleGroup
                            from subDle in dleGroup.DefaultIfEmpty()
                                // Left Join 점호
                            join att in dbc.AttendanceTable.AsEnumerable()
                                on new { Id = s.Field<long>("StudentId"), Date = DateTime.Parse(today) }
                                equals new { Id = att.Field<long>("StudentId"), Date = att.Field<DateTime>("TargetDate") } into attGroup
                            from subAtt in attGroup.DefaultIfEmpty()

                            where ra.Field<long>("RoomId") == long.Parse(roomId) && ra.IsNull("ReleasedOn")
                            select new
                            {
                                StudentId = s["StudentId"],
                                Name = s["Name"],
                                // 상태 우선순위 결정: 외박신청 > 점호결과(미귀가) > 일반
                                StatusDisplay = (subDle != null) ? subDle["Type"].ToString() :
                                                (subAtt != null && subAtt["Status"].ToString() == "미귀가") ? "미귀가" : "재실"
                            };

                DataTable dtOccupants = new DataTable();
                dtOccupants.Columns.Add("StudentId");
                dtOccupants.Columns.Add("Name");
                dtOccupants.Columns.Add("StatusDisplay");

                foreach (var item in query)
                {
                    dtOccupants.Rows.Add(item.StudentId, item.Name, item.StatusDisplay);
                }

                UC_RoomCard card = new UC_RoomCard();
                // isManageMode = false (현황 모드: 상태에 따라 색상이 변함)
                card.SetRoomData(roomId, roomNo, capacity, dtOccupants.Select(), false);

                // 클릭 시 상세 정보 팝업
                card.OnBedClicked += (rId, bedIdx, sId) =>
                {
                    if (!string.IsNullOrEmpty(sId)) ShowStudentDetail(sId);
                };

                flowStatusPanel.Controls.Add(card);
            }

            flowStatusPanel.ResumeLayout();
        }

        private void ShowStudentDetail(string studentId)
        {
            long id = long.Parse(studentId);
            DataRow s = dbc.StudentTable.Select($"StudentId = {id}").FirstOrDefault();
            if (s != null)
            {
                MessageBox.Show($"[학생 상세 정보]\n\n학번: {s["StudentNo"]}\n이름: {s["Name"]}\n학과: {s["Department"]}\n전화: {s["Phone"]}", "학생 정보");
            }
        }
    }
}