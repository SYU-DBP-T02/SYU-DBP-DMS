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
    // B 개발자 담당 (B1: 기준 정보 관리)
    public partial class UC_Admin_Settings : UserControl
    {
        private DBClass dbc;
        public UC_Admin_Settings()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;

            // (B 개발자) TODO:
            // 3개의 탭(학기, 기숙사동, 호실)에 있는
            // DataGridView에 데이터를 바인딩하는 로직 구현
            // 예: gridTerms.DataSource = this.dbc.AcademicTermTable;
            // 예: gridDormitories.DataSource = this.dbc.DormitoryTable;
            // 예: gridRooms.DataSource = this.dbc.RoomTable;

            // 호실 관리 탭의 '기숙사동' 콤보박스도 채워야 함
            // cmbDormitory.DataSource = this.dbc.DormitoryTable;
            // cmbDormitory.DisplayMember = "Name";
            // cmbDormitory.ValueMember = "DormitoryId";
        }

        // (B 개발자) TODO:
        // 1. 각 탭(학기, 동, 호실)의 그리드 CellClick 이벤트 구현
        // 2. 각 탭의 신규/저장/삭제 버튼 이벤트 로직 구현
        //    (예: btnSaveTerm_Click, btnSaveDorm_Click, btnSaveRoom_Click)
        //    (dbc.UpdateChanges("AcademicTerm") 등 호출)
    }
}