using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
    // 이 대리자는 부모 컨트롤(Manage/Status)로 이벤트를 전달하기 위해 사용
    public delegate void BedClickHandler(string roomId, int bedIndex, string currentStudentId);

    public partial class UC_RoomCard : UserControl
    {
        public event BedClickHandler OnBedClicked; // 침대 클릭 시 발생시킬 이벤트

        private string _roomId;
        private string _roomNo;
        private int _capacity;

        public UC_RoomCard()
        {
            InitializeComponent();
            // 카드 디자인 설정 (테두리 등)
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
            this.Size = new Size(180, 180); // 카드 크기
        }

        // 데이터 주입 메서드
        public void SetRoomData(string roomId, string roomNo, int capacity, DataRow[] occupants, bool isManageMode)
        {
            _roomId = roomId;
            _roomNo = roomNo;
            _capacity = capacity;

            // 1. 상단 호실 번호 설정
            lblRoomNo.Text = $"{roomNo}호";
            lblRoomNo.BackColor = Color.DarkBlue;
            lblRoomNo.ForeColor = Color.White;
            lblRoomNo.TextAlign = ContentAlignment.MiddleCenter;
            lblRoomNo.Dock = DockStyle.Top;

            // 2. 침대(슬롯) 생성
            panelBeds.Controls.Clear(); // 기존 버튼 초기화

            for (int i = 0; i < capacity; i++)
            {
                Button btnBed = new Button();
                btnBed.Dock = DockStyle.Top;
                btnBed.Height = 35;
                btnBed.FlatStyle = FlatStyle.Flat;
                btnBed.TextAlign = ContentAlignment.MiddleLeft;
                btnBed.Tag = i; // 침대 번호 저장

                // 해당 슬롯에 학생이 있는지 확인
                if (i < occupants.Length)
                {
                    DataRow student = occupants[i];
                    string name = student["Name"].ToString();
                    string status = student["StatusDisplay"].ToString(); // 쿼리에서 가져올 외박/점호 상태

                    btnBed.Text = $"{name} ({status})";

                    // [현황 모드] 상태에 따른 색상 처리 (레퍼런스처럼)
                    if (status == "외박") btnBed.BackColor = Color.Yellow;
                    else if (status == "미귀가") btnBed.BackColor = Color.Red;
                    else btnBed.BackColor = Color.LightGray; // 일반 입사생

                    // 학생 ID 저장 (퇴실 처리를 위해)
                    btnBed.Name = student["StudentId"].ToString();
                }
                else
                {
                    // 빈 자리
                    btnBed.Text = "(빈 자리)";
                    btnBed.BackColor = Color.White;
                    btnBed.Name = "EMPTY";
                }

                // 클릭 이벤트 연결
                btnBed.Click += (s, e) =>
                {
                    Button b = s as Button;
                    string studentId = (b.Name == "EMPTY") ? null : b.Name;
                    // 부모에게 알림
                    OnBedClicked?.Invoke(_roomId, (int)b.Tag, studentId);
                };

                panelBeds.Controls.Add(btnBed);
            }
        }
    }
}