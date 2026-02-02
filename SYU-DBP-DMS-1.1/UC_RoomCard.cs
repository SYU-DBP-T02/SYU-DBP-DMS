using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
    // 델리게이트 정의
    public delegate void BedClickHandler(string roomId, int bedIndex, string currentStudentId);

    public partial class UC_RoomCard : UserControl
    {
        public event BedClickHandler OnBedClicked;

        // 멤버 변수
        private string _roomId;
        private string _roomNo;

        public UC_RoomCard()
        {
            InitializeComponent();
            // 디자인 초기화
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
            this.Size = new Size(180, 180);
        }

        /// <summary>
        /// 방 데이터 설정 (순수 DataRow 배열 사용)
        /// </summary>
        /// <param name="roomId">DB상 RoomId (PK)</param>
        /// <param name="roomNo">호실 번호 (예: 101)</param>
        /// <param name="capacity">수용 인원</param>
        /// <param name="occupants">현재 거주 중인 학생 목록 (DataRow 배열)</param>
        /// <param name="isManageMode">관리 모드 여부 (True: 단순표시, False: 상태별 색상)</param>
        public void SetRoomData(string roomId, string roomNo, int capacity, DataRow[] occupants, bool isManageMode)
        {
            _roomId = roomId;
            _roomNo = roomNo;

            // 1. 헤더 설정
            lblRoomNo.Text = $"{roomNo}호";

            // 2. 패널 초기화
            panelBeds.Controls.Clear();

            // 3. 침대(버튼) 생성 루프
            for (int i = 0; i < capacity; i++)
            {
                Button btnBed = new Button();
                btnBed.Dock = DockStyle.Top;
                btnBed.Height = 35;
                btnBed.FlatStyle = FlatStyle.Flat;
                btnBed.TextAlign = ContentAlignment.MiddleLeft;
                btnBed.Tag = i; // 침대 번호(슬롯 인덱스)
                btnBed.Margin = new Padding(2);

                // 해당 슬롯에 학생 데이터가 존재하는지 확인
                if (i < occupants.Length)
                {
                    DataRow row = occupants[i];

                    // DB 컬럼 Null 처리 및 안전한 문자열 변환
                    string studentId = row["StudentId"].ToString();
                    string name = row["Name"] != DBNull.Value ? row["Name"].ToString() : "이름없음";
                    string status = row["StatusDisplay"] != DBNull.Value ? row["StatusDisplay"].ToString() : "재실";

                    btnBed.Text = $"{name} ({status})";
                    btnBed.Name = studentId; // 버튼 이름에 학번 저장 (식별용)

                    // [현황 모드]일 때만 상태별 색상 적용
                    if (!isManageMode)
                    {
                        switch (status)
                        {
                            case "외박": btnBed.BackColor = Color.Yellow; break;
                            case "미귀가": btnBed.BackColor = Color.Red; btnBed.ForeColor = Color.White; break;
                            case "면제": btnBed.BackColor = Color.LightGreen; break;
                            default: btnBed.BackColor = Color.LightGray; break; // 재실/출석
                        }
                    }
                    else
                    {
                        // [배정 모드]는 단순 회색 처리
                        btnBed.BackColor = Color.LightGray;
                    }
                }
                else
                {
                    // 빈 자리
                    btnBed.Text = "(빈 자리)";
                    btnBed.BackColor = Color.White;
                    btnBed.Name = "EMPTY"; // 식별자
                }

                // 클릭 이벤트 연결
                btnBed.Click += BtnBed_Click;

                // 패널에 추가 (Dock=Top이므로 역순 추가 주의 -> 여기선 단순 리스트라 무관하거나 BringToFront 사용 고려)
                panelBeds.Controls.Add(btnBed);
                btnBed.BringToFront(); // 위에서부터 순서대로 쌓이게 조정
            }
        }

        private void BtnBed_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                string sId = (btn.Name == "EMPTY") ? null : btn.Name;
                OnBedClicked?.Invoke(_roomId, (int)btn.Tag, sId);
            }
        }
    }
}