using System;
using System.Data;
using System.Drawing;
using System.Linq; // LINQ namespace but strictly not using LINQ methods in logic
using System.Windows.Forms;
using Oracle.DataAccess.Client; // 추가

namespace SYU_DBP_DMS_1_1
{
    public partial class UC_Assignment_Manage : UserControl
    {
        private DBClass dbc;

        public UC_Assignment_Manage()
        {
            InitializeComponent();

            gridStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridStudents.MultiSelect = true;
            gridStudents.RowHeadersVisible = false;
            gridStudents.ReadOnly = true;
            gridStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.VisibleChanged += UC_Assignment_Manage_VisibleChanged;
        }

        private void UC_Assignment_Manage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible && dbc != null)
            {
                LoadStudentList();

                if (cmbDormitory.SelectedValue != null &&
                    long.TryParse(cmbDormitory.SelectedValue.ToString(), out long dormId))
                {
                    LoadRoomCards(dormId);
                }
            }
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            if (this.dbc != null)
            {
                LoadDormitoryCombo();
                LoadStudentList();
            }
        }

        private void LoadDormitoryCombo()
        {
            try
            {
                string sql = "SELECT DormitoryId, Name FROM Dormitory ORDER BY Name";
                DataTable dt = dbc.DB_ExecuteReader(sql);

                cmbDormitory.SelectedIndexChanged -= cmbDormitory_SelectedIndexChanged;

                cmbDormitory.DisplayMember = "Name";
                cmbDormitory.ValueMember = "DormitoryId";
                cmbDormitory.DataSource = dt;

                cmbDormitory.SelectedIndexChanged += cmbDormitory_SelectedIndexChanged;

                if (cmbDormitory.Items.Count > 0)
                {
                    cmbDormitory.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("기숙사 목록 로드 실패: " + ex.Message);
            }
        }

        private void LoadStudentList()
        {
            try
            {
                string sql = @"
                    SELECT S.StudentId, S.StudentNo, S.Name, S.Department, S.Gender 
                    FROM Student S
                    WHERE S.Status = '입사' 
                      AND S.IsDeleted = 0
                      AND S.StudentId NOT IN (
                          SELECT STR.StudentId
                          FROM RoomAssignment RA
                          JOIN StudentTermResidency STR ON RA.StudentTermResidencyId = STR.StudentTermResidencyId
                          WHERE RA.ReleasedOn IS NULL
                      )
                    ORDER BY S.Name ASC";

                DataTable dt = dbc.DB_ExecuteReader(sql);
                gridStudents.DataSource = dt;

                if (gridStudents.Columns.Contains("StudentId")) gridStudents.Columns["StudentId"].Visible = false;

                if (gridStudents.Columns.Contains("StudentNo")) gridStudents.Columns["StudentNo"].HeaderText = "학번";
                if (gridStudents.Columns.Contains("Name")) gridStudents.Columns["Name"].HeaderText = "이름";
                if (gridStudents.Columns.Contains("Department")) gridStudents.Columns["Department"].HeaderText = "학과";
                if (gridStudents.Columns.Contains("Gender")) gridStudents.Columns["Gender"].HeaderText = "성별";
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 목록 로드 실패: " + ex.Message);
            }
        }

        private void cmbDormitory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDormitory.SelectedValue != null)
            {
                if (long.TryParse(cmbDormitory.SelectedValue.ToString(), out long dormId))
                {
                    LoadRoomCards(dormId);
                }
            }
        }

        private void LoadRoomCards(long dormId)
        {
            flowRoomPanel.Controls.Clear();
            flowRoomPanel.SuspendLayout();

            try
            {
                // [수정] 매개변수화 SELECT
                string roomSql = "SELECT RoomId, RoomNo, Capacity FROM Room WHERE DormitoryId = :dormId ORDER BY RoomNo";
                OracleParameter[] rParams = { new OracleParameter("dormId", dormId) };
                DataTable dtRooms = dbc.DB_ExecuteReader(roomSql, rParams);

                string occupantSql = @"
                    SELECT 
                        RA.RoomId, 
                        S.StudentId, 
                        S.Name, 
                        S.Status AS StatusDisplay
                    FROM RoomAssignment RA
                    JOIN StudentTermResidency STR ON RA.StudentTermResidencyId = STR.StudentTermResidencyId
                    JOIN Student S ON STR.StudentId = S.StudentId
                    WHERE RA.DormitoryId = :dormId 
                      AND RA.ReleasedOn IS NULL";

                // 파라미터는 한번 사용된 후 Dispose 되지 않으므로 새로 생성하거나 재사용 가능
                OracleParameter[] oParams = { new OracleParameter("dormId", dormId) };
                DataTable dtOccupants = dbc.DB_ExecuteReader(occupantSql, oParams);

                foreach (DataRow roomRow in dtRooms.Rows)
                {
                    string roomId = roomRow["RoomId"].ToString();
                    string rawRoomNo = roomRow["RoomNo"].ToString();
                    string roomNo = rawRoomNo.Replace("호", "");
                    int capacity = Convert.ToInt32(roomRow["Capacity"]);

                    DataRow[] occupants = dtOccupants.Select($"RoomId = {roomId}");

                    UC_RoomCard card = new UC_RoomCard();
                    card.SetRoomData(roomId, roomNo, capacity, occupants, true);
                    card.OnBedClicked += Card_OnBedClicked;

                    flowRoomPanel.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("호실 정보 로드 실패: " + ex.Message);
            }
            finally
            {
                flowRoomPanel.ResumeLayout();
            }
        }

        private void Card_OnBedClicked(string roomId, int bedIndex, string currentStudentId)
        {
            if (string.IsNullOrEmpty(currentStudentId))
            {
                if (gridStudents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("배정할 학생을 선택해주세요.");
                    return;
                }

                DataGridViewRow selectedRow = gridStudents.SelectedRows[0];
                string studentName = selectedRow.Cells["Name"].Value.ToString();
                long studentId = Convert.ToInt64(selectedRow.Cells["StudentId"].Value);

                if (MessageBox.Show($"'{studentName}' 학생을 배정하시겠습니까?", "배정", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    AssignStudent(roomId, studentId);
                }
            }
            else
            {
                long studId = long.Parse(currentStudentId);

                // [수정] 매개변수화
                string nameSql = "SELECT Name FROM Student WHERE StudentId = :id";
                DataTable dt = dbc.DB_ExecuteReader(nameSql, new OracleParameter[] { new OracleParameter("id", studId) });

                string name = dt.Rows.Count > 0 ? dt.Rows[0][0].ToString() : "학생";

                if (MessageBox.Show($"'{name}' 학생의 배정을 취소(퇴실)하시겠습니까?", "퇴실", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    UnassignStudent(studId);
                }
            }
        }

        private void AssignStudent(string roomId, long studentId)
        {
            try
            {
                // 1. 최신 입사 이력 조회
                // [수정] 매개변수화
                string resSql = "SELECT StudentTermResidencyId FROM (SELECT StudentTermResidencyId FROM StudentTermResidency WHERE StudentId = :id ORDER BY AdmissionDate DESC) WHERE ROWNUM = 1";
                OracleParameter[] p1 = { new OracleParameter("id", studentId) };
                DataTable dtRes = dbc.DB_ExecuteReader(resSql, p1);

                if (dtRes.Rows.Count == 0)
                {
                    MessageBox.Show("선택한 학생의 입사 이력(Residency)이 없습니다.\n먼저 학생 관리 탭에서 입사 이력을 등록해주세요.");
                    return;
                }
                long resId = Convert.ToInt64(dtRes.Rows[0][0]);

                // 2. 중복 확인
                string checkSql = "SELECT COUNT(*) FROM RoomAssignment WHERE StudentTermResidencyId = :resId AND ReleasedOn IS NULL";
                OracleParameter[] p2 = { new OracleParameter("resId", resId) };
                DataTable dtCheck = dbc.DB_ExecuteReader(checkSql, p2);

                if (Convert.ToInt32(dtCheck.Rows[0][0]) > 0)
                {
                    MessageBox.Show("이미 배정된 학생입니다.");
                    return;
                }

                // 3. 배정 INSERT
                string idSql = "SELECT NVL(MAX(RoomAssignmentId), 0) + 1 FROM RoomAssignment";
                DataTable dtId = dbc.DB_ExecuteReader(idSql);
                long newAssignId = Convert.ToInt64(dtId.Rows[0][0]);
                long dormId = Convert.ToInt64(cmbDormitory.SelectedValue);

                // [수정] 매개변수화 INSERT
                string insertSql = @"
                    INSERT INTO RoomAssignment (RoomAssignmentId, StudentTermResidencyId, DormitoryId, RoomId, AssignedOn, CreatedAt)
                    VALUES (:assignId, :resId, :dormId, :roomId, SYSDATE, SYSDATE)";

                OracleParameter[] p3 = {
                    new OracleParameter("assignId", newAssignId),
                    new OracleParameter("resId", resId),
                    new OracleParameter("dormId", dormId),
                    new OracleParameter("roomId", roomId)
                };

                dbc.DB_ExecuteNonQuery(insertSql, p3);

                LoadRoomCards(dormId);
                LoadStudentList();
            }
            catch (Exception ex) { MessageBox.Show("오류: " + ex.Message); }
        }

        public void RefreshData()
        {
            // 1. 배정 대기 학생 명단 갱신
            LoadStudentList();

            // 2. 현재 선택된 기숙사 방 현황도 갱신 (선택 사항)
            if (cmbDormitory.SelectedValue != null &&
                long.TryParse(cmbDormitory.SelectedValue.ToString(), out long dormId))
            {
                LoadRoomCards(dormId);
            }
        }
        private void UnassignStudent(long studentId)
        {
            try
            {
                // [수정] 매개변수화
                string findSql = @"
                    SELECT RA.RoomAssignmentId 
                    FROM RoomAssignment RA
                    JOIN StudentTermResidency STR ON RA.StudentTermResidencyId = STR.StudentTermResidencyId
                    WHERE STR.StudentId = :id AND RA.ReleasedOn IS NULL";

                DataTable dt = dbc.DB_ExecuteReader(findSql, new OracleParameter[] { new OracleParameter("id", studentId) });

                if (dt.Rows.Count > 0)
                {
                    long assignId = Convert.ToInt64(dt.Rows[0][0]);

                    // [수정] 매개변수화 UPDATE
                    string updateSql = "UPDATE RoomAssignment SET ReleasedOn = SYSDATE, UpdatedAt = SYSDATE WHERE RoomAssignmentId = :assignId";
                    dbc.DB_ExecuteNonQuery(updateSql, new OracleParameter[] { new OracleParameter("assignId", assignId) });

                    long dormId = Convert.ToInt64(cmbDormitory.SelectedValue);

                    LoadRoomCards(dormId);
                    LoadStudentList();
                }
            }
            catch (Exception ex) { MessageBox.Show("오류: " + ex.Message); }
        }
    }
}