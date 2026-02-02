using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // ODP.NET 참조
using SYU_DBP_DMS_1_1; // DBClass 네임스페이스

namespace SYU_DBP_DMS_1._1
{
    public partial class Form2 : Form
    {
        // DB 연결 객체 (Form1 등에서 넘어온 공유 객체 사용 권장하나, 여기서는 독립적으로 Open 확인)
        private DBClass dbc = new DBClass();

        private int _studentNo; // 학번 (검색 키)
        private string _studentName;

        // 내부 로직용 ID 및 기준일
        private long _studentId = -1;
        private DateTime _admissionDate;

        public Form2(int studentNo, string studentName)
        {
            InitializeComponent();

            _studentNo = studentNo;
            _studentName = studentName;

            // 폼 초기 설정
            this.Text = $"{_studentName}({_studentNo}) 학생 생활관 기록 상세";
            SetupListView();
        }

        // 폼 로드 시 실행 (생성자에서 호출해도 되지만, Load 이벤트가 안전)
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            dbc.DB_Open(); // DB 연결

            // 1. 학생 ID 및 최근 입사일 조회 (기준점 설정)
            if (LoadStudentContext())
            {
                // 2. 리스트뷰 상세 내역 로드
                LoadHistoryList();

                // 3. 통계 라벨 업데이트 (외박, 미귀가, 출석률)
                LoadStatistics();
            }
            else
            {
                MessageBox.Show("학생 정보 또는 입사 이력을 찾을 수 없습니다.");
                this.Close();
            }
        }

        private void SetupListView()
        {
            listView1.View = View.Details;
            listView1.GridLines = true;
            listView1.FullRowSelect = true;

            listView1.Columns.Clear();
            listView1.Columns.Add("날짜", 120, HorizontalAlignment.Center);
            listView1.Columns.Add("유형", 80, HorizontalAlignment.Center);
            listView1.Columns.Add("내용/사유", 300, HorizontalAlignment.Left);
            listView1.Columns.Add("기록일시", 150, HorizontalAlignment.Center);
        }

        // [Step 1] 학번으로 StudentId와 최신 입사일(Active Term) 가져오기
        private bool LoadStudentContext()
        {
            bool isSuccess = false;
            try
            {
                // 가장 최근의 입사일(AdmissionDate)을 가져옴 (ROWNUM = 1)
                string sql = @"
                    SELECT StudentId, AdmissionDate 
                    FROM (
                        SELECT S.StudentId, STR.AdmissionDate 
                        FROM Student S
                        JOIN StudentTermResidency STR ON S.StudentId = STR.StudentId
                        WHERE S.StudentNo = :studentNo
                        ORDER BY STR.AdmissionDate DESC
                    )
                    WHERE ROWNUM = 1";

                using (OracleCommand cmd = new OracleCommand(sql, dbc.conn))
                {
                    // 매개변수 바인딩 (문자열로 변환하여 안전하게 전달)
                    cmd.Parameters.Add(new OracleParameter("studentNo", _studentNo.ToString()));

                    using (OracleDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            _studentId = Convert.ToInt64(rdr["StudentId"]);
                            _admissionDate = Convert.ToDateTime(rdr["AdmissionDate"]);
                            isSuccess = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 정보 조회 중 오류: " + ex.Message);
            }
            return isSuccess;
        }

        // [Step 2] 상세 내역 리스트뷰 출력 (점호 결과만 조회)
        private void LoadHistoryList()
        {
            listView1.Items.Clear();
            try
            {
                // 수정됨: DailyLeaveExemption(신청내역) 부분 제거
                // 오직 Attendance(점호결과) 테이블에서 '출석'이 아닌 특이사항만 조회
                string sql = @"
            SELECT 
                TargetDate, 
                '점호결과' AS Category, 
                Status || ' - ' || Memo AS Memo, 
                CreatedAt
            FROM Attendance
            WHERE StudentId = :id 
              AND TargetDate >= :startDate 
              AND Status != '출석'  -- 정상 출석은 제외하고 특이사항만 조회
            ORDER BY TargetDate DESC";

                using (OracleCommand cmd = new OracleCommand(sql, dbc.conn))
                {
                    cmd.Parameters.Add(new OracleParameter("id", _studentId));
                    cmd.Parameters.Add(new OracleParameter("startDate", OracleDbType.Date) { Value = _admissionDate });

                    using (OracleDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            DateTime tDate = Convert.ToDateTime(rdr["TargetDate"]);
                            string category = rdr["Category"].ToString();
                            string memo = rdr["Memo"] == DBNull.Value ? "" : rdr["Memo"].ToString();
                            DateTime cDate = Convert.ToDateTime(rdr["CreatedAt"]);

                            ListViewItem item = new ListViewItem(tDate.ToString("yyyy-MM-dd"));
                            item.SubItems.Add(category);
                            item.SubItems.Add(memo);
                            item.SubItems.Add(cDate.ToString("yyyy-MM-dd HH:mm"));

                            // '미귀가'가 포함된 경우 빨간색 강조 (Status가 컬럼에 포함되어 있으므로 감지 가능)
                            if (memo.Contains("미귀가"))
                            {
                                item.ForeColor = Color.Red;
                            }

                            listView1.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("점호 결과 내역 로드 오류: " + ex.Message);
            }
        }

        // [Step 3] 통계 집계 (외박 횟수, 미귀가 횟수, 점호 출석률)
        private void LoadStatistics()
        {
            try
            {
                // 1. 외박 신청 횟수 (DailyLeaveExemption)
                // 2. 미귀가 횟수 (Attendance)
                // 3. 점호 통계 (Attendance) - 총 횟수, 출석 횟수

                // 쿼리를 각각 실행하여 값을 가져옵니다. (명확성 및 유지보수 용이)

                // ---------------------------------------------------------
                // A. 외박 신청 횟수
                // ---------------------------------------------------------
                int leaveCount = 0;
                string sqlLeave = @"
                    SELECT COUNT(*) 
                    FROM DailyLeaveExemption 
                    WHERE StudentId = :id 
                      AND Type = '외박' 
                      AND TargetDate >= :startDate";

                using (OracleCommand cmd = new OracleCommand(sqlLeave, dbc.conn))
                {
                    cmd.Parameters.Add(new OracleParameter("id", _studentId));
                    cmd.Parameters.Add(new OracleParameter("startDate", OracleDbType.Date) { Value = _admissionDate });
                    leaveCount = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // ---------------------------------------------------------
                // B. 미귀가 횟수
                // ---------------------------------------------------------
                int absenceCount = 0;
                string sqlAbsence = @"
                    SELECT COUNT(*) 
                    FROM Attendance 
                    WHERE StudentId = :id 
                      AND Status = '미귀가' 
                      AND TargetDate >= :startDate";

                using (OracleCommand cmd = new OracleCommand(sqlAbsence, dbc.conn))
                {
                    cmd.Parameters.Add(new OracleParameter("id", _studentId));
                    cmd.Parameters.Add(new OracleParameter("startDate", OracleDbType.Date) { Value = _admissionDate });
                    absenceCount = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // ---------------------------------------------------------
                // C. 점호 출석률 (출석 / 전체점호)
                // ---------------------------------------------------------
                int totalRollCall = 0;
                int presentCount = 0;

                string sqlRollCall = @"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN Status = '출석' THEN 1 ELSE 0 END) AS Present
                    FROM Attendance
                    WHERE StudentId = :id 
                      AND TargetDate >= :startDate";

                using (OracleCommand cmd = new OracleCommand(sqlRollCall, dbc.conn))
                {
                    cmd.Parameters.Add(new OracleParameter("id", _studentId));
                    cmd.Parameters.Add(new OracleParameter("startDate", OracleDbType.Date) { Value = _admissionDate });

                    using (OracleDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            // DB NULL 처리 (점호 기록이 없을 경우)
                            if (rdr["Total"] != DBNull.Value) totalRollCall = Convert.ToInt32(rdr["Total"]);
                            if (rdr["Present"] != DBNull.Value) presentCount = Convert.ToInt32(rdr["Present"]);
                        }
                    }
                }

                // ---------------------------------------------------------
                // D. UI 업데이트
                // ---------------------------------------------------------
                // 외박 신청 횟수 (Label3)
                label3.Text = $"{leaveCount} 회";

                // 미귀가 횟수 (Label5)
                label5.Text = $"{absenceCount} 회";
                if (absenceCount > 0) label5.ForeColor = Color.Red;
                else label5.ForeColor = Color.Blue;

                // 점호 출석률 (Label4)
                double rate = 0;
                if (totalRollCall > 0)
                {
                    rate = (double)presentCount / totalRollCall * 100.0;
                }
                label4.Text = $"{rate:F1}% ({presentCount}/{totalRollCall})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("통계 산출 오류: " + ex.Message);
            }
        }
    }
}