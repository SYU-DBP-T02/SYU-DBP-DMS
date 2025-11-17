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
    // C 개발자 담당 (C2: 일일 점호 처리)
    public partial class UC_RollCall_Process : UserControl
    {
        private DBClass dbc;
        public UC_RollCall_Process()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;
            // (C 개발자) TODO: 폼 로드 시 필요한 데이터 로드
        }

        // (C 개발자) TODO:
        // 1. 기획서 P.12 "점호 인원 체크표" UI 구현
        // 2. 날짜, 기숙사동 선택 기능
        // 3. "점호 명단 불러오기" 버튼 로직
        //    (RoomAssignment, Student, DailyLeaveExemption 테이블 JOIN 필요)
        // 4. "점호 결과 저장" 버튼 로직
        //    (gridRollCall의 내용을 Attendance 테이블에 저장, dbc.UpdateChanges("Attendance"))
    }
}