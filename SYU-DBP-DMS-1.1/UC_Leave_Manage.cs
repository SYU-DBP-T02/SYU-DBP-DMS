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
    // C 개발자 담당 (C1: 외박 신청 관리)
    public partial class UC_Leave_Manage : UserControl
    {
        private DBClass dbc;
        public UC_Leave_Manage()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            // (C 개발자) TODO: 폼 로드 시 필요한 데이터 로드
            // 예: gridLeave.DataSource = this.dbc.DailyLeaveExemptionTable;
        }

        // (C 개발자) TODO:
        // 1. 학생 검색 기능 (외박 신청 대상 학생)
        // 2. 날짜 선택 (DateTimePicker) 기능
        // 3. 외박/면제 신청 신규/저장/삭제 로직 구현
        //    (dbc.UpdateChanges("DailyLeaveExemption") 호출)
    }
}