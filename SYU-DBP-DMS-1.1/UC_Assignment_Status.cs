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
    // A 개발자 담당 (B3: 배정 현황 시각화)
    public partial class UC_Assignment_Status : UserControl
    {
        private DBClass dbc;
        public UC_Assignment_Status()
        {
            InitializeComponent();
        }
        public void Init(DBClass db)
        {
            this.dbc = db;
            // (A 개발자) TODO: 폼 로드 시 현황 데이터 로드
        }

        // (A 개발자) TODO:
        // 1. 기숙사동/호실별 현황을 TreeView나 Panel 등으로 시각화
        // 2. Read-Only 기능
    }
}