using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SYU_DBP_DMS_1_1;

// 네임스페이스가 새 프로젝트 이름으로 변경되었습니다.
namespace SYU_DBP_DMS_1_1
{
    public partial class Form1 : Form
    {
        DBClass dbc;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dbc = new DBClass();
            dbc.DB_Open();

            if (dbc.DormitoryTable != null)
            {
                mainStatusStrip.Items.Add("데이터베이스 연결 성공");

                // (★★★★★)
                // 7개의 모든 UserControl들에게 DB객체(dbc)를 주입합니다.
                uc_Admin_Settings1.Init(dbc);    // (B) 기준 정보
                uc_Student1.Init(dbc);          // (A) 학생 관리
                uc_Assignment_Status1.Init(dbc); // (A) 배정 현황
                uc_Assignment_Manage1.Init(dbc); // (A) 호실 배정
                uc_Leave_Manage1.Init(dbc);     // (C) 외박 신청
                uc_RollCall_Process1.Init(dbc);  // (C) 점호 처리
                uc_RollCall_Stats1.Init(dbc);    // (C) 점호 통계

                // (★) 시작 시 첫 번째 화면을 보여줍니다.
                ShowControl(uc_Student1);
            }
            else
            {
                mainStatusStrip.Items.Add("데이터베이스 연결 실패");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (dbc != null)
            {
                dbc.DB_Close();
            }
        }

        // (★★★★★)
        // 화면을 전환하는 헬퍼 메서드
        private void ShowControl(UserControl controlToShow)
        {
            // panelContent 안의 모든 컨트롤을 순회합니다.
            foreach (Control c in panelContent.Controls)
            {
                // UserControl을 찾아서
                if (c is UserControl)
                {
                    // 모두 숨깁니다.
                    c.Visible = false;
                }
            }
            // 그리고 선택한 컨트롤 하나만 보여줍니다.
            controlToShow.Visible = true;
        }

        // --- 왼쪽 내비게이션 버튼 클릭 이벤트 핸들러 ---

        private void btnAdminSettings_Click(object sender, EventArgs e)
        {
            ShowControl(uc_Admin_Settings1); // (B1) 기준 정보
        }

        private void btnStudentManage_Click(object sender, EventArgs e)
        {
            ShowControl(uc_Student1); // (B2) 학생 관리
        }

        private void btnAssignStatus_Click(object sender, EventArgs e)
        {
            ShowControl(uc_Assignment_Status1); // (B3) 배정 현황
        }

        private void btnAssignManage_Click(object sender, EventArgs e)
        {
            ShowControl(uc_Assignment_Manage1); // (B4) 호실 배정
        }

        private void btnLeaveManage_Click(object sender, EventArgs e)
        {
            ShowControl(uc_Leave_Manage1); // (C1) 외박 신청
        }

        private void btnRollCallProcess_Click(object sender, EventArgs e)
        {
            ShowControl(uc_RollCall_Process1); // (C2) 점호 처리
        }

        private void btnRollCallStats_Click(object sender, EventArgs e)
        {
            ShowControl(uc_RollCall_Stats1); // (C3) 점호 통계
        }
    }
}