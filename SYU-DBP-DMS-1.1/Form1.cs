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

namespace SYU_DBP_DMS_1_1
{
    public partial class Form1 : Form
    {
        // DB 제어 클래스 인스턴스 (앱 전체에서 공유)
        DBClass dbc = new DBClass();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. DB 연결 시도
            dbc.DB_Open();

            // 2. 연결 상태 확인
            // 리팩토링: 기존 DataSet(DormitoryTable) 확인 로직 제거 -> ConnectionState 직접 확인
            if (dbc.conn.State == ConnectionState.Open)
            {
                // 상태바에 연결 성공 표시
                // (StatusStrip에 텍스트를 추가하면 자동으로 라벨이 생성됨)
                if (mainStatusStrip != null)
                    mainStatusStrip.Items.Add("데이터베이스 연결 성공");

                // 3. 각 기능별 유저 컨트롤(UC) 초기화 및 DB 객체 주입
                // 이 단계에서 각 UC는 내부적으로 필요한 데이터를 Load하지 않고, DB 객체만 받습니다.
                // (각 UC의 Load 이벤트나 Init 내부에서 데이터를 조회하게 됩니다.)

                // [관리 업무]
                if (uc_Admin_Settings1 != null) uc_Admin_Settings1.Init(dbc);    // 기준 정보 관리
                if (uc_Student1 != null) uc_Student1.Init(dbc);                  // 학생 관리
                if (uc_Assignment_Status1 != null) uc_Assignment_Status1.Init(dbc); // 배정 현황 조회
                if (uc_Assignment_Manage1 != null) uc_Assignment_Manage1.Init(dbc); // 호실 배정 관리

                // [사감 업무]
                if (uc_Leave_Manage1 != null) uc_Leave_Manage1.Init(dbc);        // 외박 신청
                if (uc_RollCall_Process1 != null) uc_RollCall_Process1.Init(dbc); // 점호 처리
                if (uc_RollCall_Stats1 != null) uc_RollCall_Stats1.Init(dbc);     // 점호 통계

                // 4. 초기 화면 설정 (기숙사생 관리 화면을 기본으로)
                ShowControl(uc_Student1);
            }
            else
            {
                if (mainStatusStrip != null)
                    mainStatusStrip.Items.Add("데이터베이스 연결 실패");

                MessageBox.Show("DB 연결에 실패했습니다.\nDBClass의 연결 문자열(ID/PW)을 확인해주세요.", "연결 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 폼 종료 시 DB 연결 안전하게 해제
            if (dbc != null)
            {
                dbc.DB_Close();
            }
        }

        // 화면 전환 헬퍼 메서드
        private void ShowControl(UserControl controlToShow)
        {
            if (controlToShow == null) return;

            // 메인 패널의 모든 컨트롤 숨김
            foreach (Control c in panelContent.Controls)
            {
                if (c is UserControl)
                {
                    c.Visible = false;
                }
            }

            // 선택된 컨트롤만 표시하고 최상단으로 이동
            controlToShow.Visible = true;
            controlToShow.BringToFront();
        }

        // =========================================================
        // 왼쪽 내비게이션 버튼 클릭 이벤트
        // =========================================================

        private void btnAdminSettings_Click(object sender, EventArgs e)
        {
            ShowControl(uc_Admin_Settings1);
        }

        private void btnStudentManage_Click(object sender, EventArgs e)
        {
            if (uc_Student1 != null) uc_Student1.LoadStudentGrid(); // 최신 데이터로 갱신
            ShowControl(uc_Student1);
        }

        private void btnAssignStatus_Click(object sender, EventArgs e)
        {
            
            uc_Assignment_Status1.RefreshData();
            ShowControl(uc_Assignment_Status1);
        }

        private void btnAssignManage_Click(object sender, EventArgs e)
        {
            // [수정] 화면을 보여주기 전에 데이터 최신화 호출
            if (uc_Assignment_Manage1 != null)
            {
                uc_Assignment_Manage1.RefreshData();
            }

            ShowControl(uc_Assignment_Manage1);
        }

        private void btnLeaveManage_Click(object sender, EventArgs e)
        {
            uc_Leave_Manage1.RefreshData();
            ShowControl(uc_Leave_Manage1);
        }

        private void btnRollCallProcess_Click(object sender, EventArgs e)
        {
            ShowControl(uc_RollCall_Process1);
        }

        private void btnRollCallStats_Click(object sender, EventArgs e)
        {
            ShowControl(uc_RollCall_Stats1);
        }
    }
}