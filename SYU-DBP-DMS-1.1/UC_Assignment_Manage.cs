using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
    public partial class UC_Assignment_Manage : UserControl
    {
        private DBClass dbc;

        public UC_Assignment_Manage()
        {
            InitializeComponent();

            // 그리드 다중 선택 설정
            gridStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridStudents.MultiSelect = true;
            gridStudents.RowHeadersVisible = false;
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            if (this.dbc != null)
            {
                // 1. 기숙사 콤보박스 로드
                cmbDormitory.DisplayMember = "Name";
                cmbDormitory.ValueMember = "DormitoryId";
                cmbDormitory.DataSource = new DataView(this.dbc.DormitoryTable);

                // 2. 학생 목록 로드 (입사 상태인 학생만)
                LoadStudentList();
            }
        }

        private void LoadStudentList()
        {
            if (this.dbc.StudentTable != null)
            {
                this.dbc.StudentTable.DefaultView.RowFilter = "Status = '입사'";
                gridStudents.DataSource = this.dbc.StudentTable.DefaultView;

                // 컬럼 정리
                string[] hiddenCols = { "StudentId", "Remark", "CreatedAt", "UpdatedAt", "IsDeleted", "Phone" };
                foreach (string col in hiddenCols)
                {
                    if (gridStudents.Columns.Contains(col)) gridStudents.Columns[col].Visible = false;
                }
            }
        }

        private void cmbDormitory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDormitory.SelectedValue != null)
            {
                string dormId = cmbDormitory.SelectedValue.ToString();
                LoadRoomCards(dormId);
            }
        }

        // ★ 핵심: 룸 카드 동적 생성 ㅁㄴㅇ
        private void LoadRoomCards(string dormId)
        {
            flowRoomPanel.Controls.Clear();
            flowRoomPanel.SuspendLayout();

            // 1. 해당 기숙사의 호실 목록 필터링
            DataRow[] rooms = dbc.RoomTable.Select($"DormitoryId = {dormId}", "RoomNo ASC");

            foreach (DataRow room in rooms)
            {
                string roomId = room["RoomId"].ToString();
                string roomNo = room["RoomNo"].ToString();
                int capacity = Convert.ToInt32(room["Capacity"]);

                // 2. 현재 방에 살고 있는 학생 찾기 (LINQ Join)
                // RoomAssignment(ReleasedOn IS NULL) JOIN StudentTermResidency JOIN Student
                var occupantsQuery = from ra in dbc.RoomAssignmentTable.AsEnumerable()
                                     join str in dbc.StudentTermResidencyTable.AsEnumerable()
                                        on ra.Field<long>("StudentTermResidencyId") equals str.Field<long>("StudentTermResidencyId")
                                     join s in dbc.StudentTable.AsEnumerable()
                                        on str.Field<long>("StudentId") equals s.Field<long>("StudentId")
                                     where ra.Field<long>("RoomId") == long.Parse(roomId)
                                        && ra.IsNull("ReleasedOn")
                                     select new
                                     {
                                         StudentId = s["StudentId"],
                                         Name = s["Name"],
                                         StatusDisplay = s["Status"] // 관리 모드에선 단순 상태만 표시
                                     };

                // DataTable로 변환 (UC_RoomCard에 넘기기 위함)
                DataTable dtOccupants = new DataTable();
                dtOccupants.Columns.Add("StudentId");
                dtOccupants.Columns.Add("Name");
                dtOccupants.Columns.Add("StatusDisplay");

                foreach (var item in occupantsQuery)
                {
                    dtOccupants.Rows.Add(item.StudentId, item.Name, item.StatusDisplay);
                }

                // 3. 카드 컨트롤 생성
                UC_RoomCard card = new UC_RoomCard();
                card.SetRoomData(roomId, roomNo, capacity, dtOccupants.Select(), true);

                // 이벤트 연결
                card.OnBedClicked += Card_OnBedClicked;

                flowRoomPanel.Controls.Add(card);
            }

            flowRoomPanel.ResumeLayout();
        }

        // ★ 침대 클릭 이벤트 핸들러
        private void Card_OnBedClicked(string roomId, int bedIndex, string currentStudentId)
        {
            // Case 1: 빈 자리 클릭 -> 배정
            if (string.IsNullOrEmpty(currentStudentId))
            {
                if (gridStudents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("왼쪽 목록에서 배정할 학생을 선택해주세요.");
                    return;
                }

                // 선택된 학생 한 명만 배정 (여러 명 선택했어도 클릭한 침대는 하나이므로)
                // ※ 기획에 따라 '클릭한 방에 선택한 학생들을 차례로 채워넣기'로 확장 가능
                // 여기서는 '가장 상단의 선택된 1명'을 배정하는 로직으로 구현

                DataGridViewRow selectedRow = gridStudents.SelectedRows[0];
                string studentName = selectedRow.Cells["Name"].Value.ToString();
                long studentId = Convert.ToInt64(selectedRow.Cells["StudentId"].Value);

                if (MessageBox.Show($"'{studentName}' 학생을 배정하시겠습니까?", "배정", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    AssignStudent(roomId, studentId);
                }
            }
            // Case 2: 사람 있는 자리 클릭 -> 배정 취소(퇴실)
            else
            {
                long studId = long.Parse(currentStudentId);
                DataRow studentRow = dbc.StudentTable.Select($"StudentId = {studId}").FirstOrDefault();
                string name = studentRow != null ? studentRow["Name"].ToString() : "학생";

                if (MessageBox.Show($"'{name}' 학생의 배정을 취소(퇴실 처리)하시겠습니까?", "퇴실", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    UnassignStudent(studId);
                }
            }
        }

        private void AssignStudent(string roomId, long studentId)
        {
            try
            {
                // 입사 이력 확인
                DataRow[] resRows = dbc.StudentTermResidencyTable.Select($"StudentId = {studentId}");
                if (resRows.Length == 0)
                {
                    MessageBox.Show("입사 이력이 없는 학생입니다.");
                    return;
                }
                long resId = Convert.ToInt64(resRows[resRows.Length - 1]["StudentTermResidencyId"]);

                // 중복 배정 확인
                DataRow[] exists = dbc.RoomAssignmentTable.Select($"StudentTermResidencyId = {resId} AND ReleasedOn IS NULL");
                if (exists.Length > 0)
                {
                    MessageBox.Show("이미 배정된 학생입니다.");
                    return;
                }

                // Insert
                DataRow newRow = dbc.RoomAssignmentTable.NewRow();
                newRow["StudentTermResidencyId"] = resId;
                newRow["RoomId"] = long.Parse(roomId);
                newRow["AssignedOn"] = DateTime.Now;
                dbc.RoomAssignmentTable.Rows.Add(newRow);
                dbc.UpdateChanges("RoomAssignment");

                // UI 갱신 (현재 기숙사 다시 로드)
                LoadRoomCards(cmbDormitory.SelectedValue.ToString());
            }
            catch (Exception ex) { MessageBox.Show("오류: " + ex.Message); }
        }

        private void UnassignStudent(long studentId)
        {
            try
            {
                // 현재 배정 정보 찾기
                // Join을 통해 RoomAssignmentId를 찾아야 함
                var query = from ra in dbc.RoomAssignmentTable.AsEnumerable()
                            join str in dbc.StudentTermResidencyTable.AsEnumerable() on ra.Field<long>("StudentTermResidencyId") equals str.Field<long>("StudentTermResidencyId")
                            where str.Field<long>("StudentId") == studentId && ra.IsNull("ReleasedOn")
                            select ra;

                DataRow assignRow = query.FirstOrDefault();
                if (assignRow != null)
                {
                    assignRow["ReleasedOn"] = DateTime.Now;
                    dbc.UpdateChanges("RoomAssignment");
                    LoadRoomCards(cmbDormitory.SelectedValue.ToString());
                }
            }
            catch (Exception ex) { MessageBox.Show("오류: " + ex.Message); }
        }
    }
}