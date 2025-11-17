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
    // C 개발자 담당 (C3: 점호 통계)
    public partial class UC_RollCall_Stats : UserControl
    {
        private DBClass dbc;
        public UC_RollCall_Stats()
        {
            InitializeComponent();
        }
        public void Init(DBClass db)
        {
            this.dbc = db;
            // (C 개발자) TODO: 폼 로드 시 필요한 데이터 로드
        }

        // (C 개발자) TODO:
        // 1. 기간별, 학생별 통계 조회 기능 구현 (Read-Only)
        // 2. Chart 컨트롤 등을 사용한 시각화 (선택 사항)
    }
}