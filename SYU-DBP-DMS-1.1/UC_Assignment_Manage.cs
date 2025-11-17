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
    // A 개발자 담당 (B4: 호실 배정)
    public partial class UC_Assignment_Manage : UserControl
    {
        private DBClass dbc;
        public UC_Assignment_Manage()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            // (A 개발자) TODO: 폼 로드 시 필요한 데이터(기숙사동 콤보박스 등) 로드
        }

        // (A 개발자) TODO:
        // 1. 기숙사동 콤보박스 선택 시 -> 호실 목록(gridRooms) 로드
        // 2. 호실 목록(gridRooms) 클릭 시 -> 해당 호실 배정 현황(gridRoomMates) 로드
        // 3. 학생 검색 기능
        // 4. 학생 배정 / 퇴사 처리 로직 구현
    }
}