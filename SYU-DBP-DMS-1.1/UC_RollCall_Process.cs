using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // 추가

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

        private void btnLoadList_Click(object sender, EventArgs e)
        {
            if (cmbDormitory.SelectedValue == null)
            {
                MessageBox.Show("기숙사를 선택해주세요.");
                return;
            }

            long dormId = Convert.ToInt64(cmbDormitory.SelectedValue);
            DateTime targetDate = dtpDate.Value.Date;

            gridRollCall.Rows.Clear();

            try
            {
                // [수정] 매개변수화 SELECT
                string sql = @"
                    SELECT 
                        s.StudentId, 
                        s.Name, 
                        r.RoomNo,
                        a.Status AS AttStatus,
                        a.Memo AS AttMemo,
                        dle.Type AS LeaveType
                    FROM RoomAssignment ra
                    JOIN StudentTermResidency str ON ra.StudentTermResidencyId = str.StudentTermResidencyId
                    JOIN Student s ON str.StudentId = s.StudentId
                    JOIN Room r ON ra.DormitoryId = r.DormitoryId AND ra.RoomId = r.RoomId
                    LEFT JOIN Attendance a ON s.StudentId = a.StudentId AND a.TargetDate = :targetDate
                    LEFT JOIN DailyLeaveExemption dle ON s.StudentId = dle.StudentId AND dle.TargetDate = :targetDate
                    WHERE ra.DormitoryId = :dormId 
                      AND ra.ReleasedOn IS NULL
                    ORDER BY r.RoomNo ASC";

                OracleParameter[] parameters = {
                    new OracleParameter("targetDate", OracleDbType.Date) { Value = targetDate }, // 같은 이름 파라미터는 위치 기반이 아니면 재사용 가능하지만, 명확하게 두번 선언도 가능
                    new OracleParameter("dormId", dormId)
                };

                // OracleClient는 이름 기반 파라미터 바인딩 지원
                DataTable dtResult = dbc.DB_ExecuteReader(sql, parameters);

                foreach (DataRow row in dtResult.Rows)
                {
                    long studentId = Convert.ToInt64(row["StudentId"]);
                    string name = row["Name"].ToString();
                    string roomNo = row["RoomNo"].ToString();

                    string status = "출석";
                    string memo = "";

                    string attStatus = row["AttStatus"]?.ToString();
                    string leaveType = row["LeaveType"]?.ToString();

                    if (!string.IsNullOrEmpty(attStatus))
                    {
                        status = attStatus;
                        memo = row["AttMemo"]?.ToString();
                    }
                    else if (!string.IsNullOrEmpty(leaveType))
                    {
                        status = leaveType;
                        memo = "신청 내역 자동 반영";
                    }

                    int rowIdx = gridRollCall.Rows.Add();
                    DataGridViewRow gridRow = gridRollCall.Rows[rowIdx];

                    gridRow.Cells["colRoomNo"].Value = roomNo;
                    gridRow.Cells["colName"].Value = name;
                    gridRow.Cells["colStudentId"].Value = studentId;
                    gridRow.Cells["colStatus"].Value = status;
                    gridRow.Cells["colMemo"].Value = memo;

                    UpdateRowColor(gridRow, status);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("명단 불러오기 실패: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            gridRollCall.EndEdit();

            DateTime targetDate = dtpDate.Value.Date;
            int successCount = 0;

            try
            {
                foreach (DataGridViewRow row in gridRollCall.Rows)
                {
                    if (row.IsNewRow) continue;

                    long studentId = Convert.ToInt64(row.Cells["colStudentId"].Value);
                    string status = row.Cells["colStatus"].Value?.ToString() ?? "출석";
                    string memo = row.Cells["colMemo"].Value?.ToString() ?? "";

                    // [수정] 매개변수화 (중복 체크)
                    string checkSql = @"
                        SELECT COUNT(*) 
                        FROM Attendance 
                        WHERE StudentId = :studentId 
                          AND TargetDate = :targetDate";

                    OracleParameter[] pCheck = {
                        new OracleParameter("studentId", studentId),
                        new OracleParameter("targetDate", OracleDbType.Date) { Value = targetDate }
                    };

                    DataTable dtCheck = dbc.DB_ExecuteReader(checkSql, pCheck);
                    int count = Convert.ToInt32(dtCheck.Rows[0][0]);

                    if (count > 0)
                    {
                        // [수정] 매개변수화 UPDATE
                        string updateSql = @"
                            UPDATE Attendance 
                            SET Status = :status, 
                                Memo = :memo, 
                                UpdatedAt = SYSTIMESTAMP 
                            WHERE StudentId = :studentId 
                              AND TargetDate = :targetDate";

                        OracleParameter[] pUpdate = {
                            new OracleParameter("status", status),
                            new OracleParameter("memo", memo),
                            new OracleParameter("studentId", studentId),
                            new OracleParameter("targetDate", OracleDbType.Date) { Value = targetDate }
                        };

                        dbc.DB_ExecuteNonQuery(updateSql, pUpdate);
                    }
                    else
                    {
                        // ID 채번
                        string idSql = "SELECT NVL(MAX(AttendanceId), 0) + 1 FROM Attendance";
                        DataTable dtId = dbc.DB_ExecuteReader(idSql);
                        long newId = Convert.ToInt64(dtId.Rows[0][0]);

                        // [수정] 매개변수화 INSERT
                        string insertSql = @"
                            INSERT INTO Attendance (AttendanceId, StudentId, TargetDate, Status, Memo, CreatedAt)
                            VALUES (:newId, :studentId, :targetDate, :status, :memo, SYSDATE)";

                        OracleParameter[] pInsert = {
                            new OracleParameter("newId", newId),
                            new OracleParameter("studentId", studentId),
                            new OracleParameter("targetDate", OracleDbType.Date) { Value = targetDate },
                            new OracleParameter("status", status),
                            new OracleParameter("memo", memo)
                        };

                        dbc.DB_ExecuteNonQuery(insertSql, pInsert);
                    }
                    successCount++;
                }

                MessageBox.Show($"점호 결과 {successCount}건이 저장되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("저장 중 오류 발생: " + ex.Message);
            }
        }

        private void gridRollCall_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == gridRollCall.Columns["colStatus"].Index)
            {
                string status = gridRollCall.Rows[e.RowIndex].Cells["colStatus"].Value?.ToString();
                UpdateRowColor(gridRollCall.Rows[e.RowIndex], status);
            }
        }

        private void gridRollCall_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gridRollCall.IsCurrentCellDirty)
            {
                gridRollCall.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void UpdateRowColor(DataGridViewRow row, string status)
        {
            if (status == "미귀가") row.DefaultCellStyle.BackColor = Color.MistyRose;
            else if (status == "외박" || status == "면제") row.DefaultCellStyle.BackColor = Color.LightYellow;
            else row.DefaultCellStyle.BackColor = Color.White;
        }
    }
}