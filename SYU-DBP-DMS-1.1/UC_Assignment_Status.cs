using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // 추가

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
                lblDate.Text = DateTime.Now.ToString("yyyy년 MM월 dd일 (ddd) 기준");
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
                    LoadStatusCards(dormId);
                }
            }
        }

        private void LoadStatusCards(long dormId)
        {
            flowStatusPanel.Controls.Clear();
            flowStatusPanel.SuspendLayout();

            try
            {
                // [수정] 매개변수화 SELECT
                string roomSql = "SELECT RoomId, RoomNo, Capacity FROM Room WHERE DormitoryId = :dormId ORDER BY RoomNo";
                OracleParameter[] p1 = { new OracleParameter("dormId", dormId) };
                DataTable dtRooms = dbc.DB_ExecuteReader(roomSql, p1);

                // [수정] 매개변수화 SELECT (JOIN)
                string occupantSql = @"
                    SELECT 
                        RA.RoomId,
                        S.StudentId,
                        S.Name,
                        S.StudentNo,
                        CASE 
                            WHEN DLE.Type IS NOT NULL THEN DLE.Type   
                            WHEN A.Status = '미귀가' THEN '미귀가'     
                            ELSE '재실'                               
                        END AS StatusDisplay
                    FROM RoomAssignment RA
                    JOIN StudentTermResidency STR ON RA.StudentTermResidencyId = STR.StudentTermResidencyId
                    JOIN Student S ON STR.StudentId = S.StudentId
                    LEFT JOIN DailyLeaveExemption DLE 
                        ON S.StudentId = DLE.StudentId AND DLE.TargetDate = TRUNC(SYSDATE)
                    LEFT JOIN Attendance A 
                        ON S.StudentId = A.StudentId AND A.TargetDate = TRUNC(SYSDATE)
                    WHERE RA.DormitoryId = :dormId 
                      AND RA.ReleasedOn IS NULL";

                OracleParameter[] p2 = { new OracleParameter("dormId", dormId) };
                DataTable dtOccupants = dbc.DB_ExecuteReader(occupantSql, p2);

                foreach (DataRow roomRow in dtRooms.Rows)
                {
                    string roomId = roomRow["RoomId"].ToString();
                    string roomNo = roomRow["RoomNo"].ToString();
                    int capacity = Convert.ToInt32(roomRow["Capacity"]);

                    DataRow[] occupants = dtOccupants.Select($"RoomId = {roomId}");

                    UC_RoomCard card = new UC_RoomCard();
                    card.SetRoomData(roomId, roomNo, capacity, occupants, false);
                    card.OnBedClicked += Card_OnBedClicked;

                    flowStatusPanel.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("현황 조회 실패: " + ex.Message);
            }
            finally
            {
                flowStatusPanel.ResumeLayout();
            }
        }

        private void Card_OnBedClicked(string roomId, int bedIndex, string currentStudentId)
        {
            if (string.IsNullOrEmpty(currentStudentId)) return;

            try
            {
                long studentId = Convert.ToInt64(currentStudentId);
                // [수정] 매개변수화
                string sql = "SELECT StudentNo, Name, Department, Phone, Status FROM Student WHERE StudentId = :id";
                OracleParameter[] p = { new OracleParameter("id", studentId) };

                DataTable dt = dbc.DB_ExecuteReader(sql, p);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string info = $"[학생 상세 정보]\n\n" +
                                  $"학번: {row["StudentNo"]}\n" +
                                  $"이름: {row["Name"]}\n" +
                                  $"학과: {row["Department"]}\n" +
                                  $"전화: {row["Phone"]}\n" +
                                  $"상태: {row["Status"]}";

                    MessageBox.Show(info, "학생 정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 정보 조회 오류: " + ex.Message);
            }
        }

        public void RefreshData()
        {
            if (cmbDormitory.SelectedValue != null && long.TryParse(cmbDormitory.SelectedValue.ToString(), out long dormId))
            {
                LoadStatusCards(dormId);
            }
        }
    }
}