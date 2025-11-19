using System;
using System.Data;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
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
            if (this.dbc != null)
            {
                // 1. 학기 테이블 바인딩 (AcademicTerm)
                gridTerms.DataSource = this.dbc.AcademicTermTable;

                // 2. 기숙사 테이블 바인딩 (Dormitory)
                gridDormitories.DataSource = this.dbc.DormitoryTable;

                // 3. 호실 테이블 바인딩 (Room)
                gridRooms.DataSource = this.dbc.RoomTable;

                // 4. 호실 관리 탭의 콤보박스 설정
                // (주의: 바인딩된 DataTable을 그대로 쓰면 포인터가 움직일 수 있으므로 View 사용 권장)
                cmbSelectDormForRoom.DisplayMember = "Name";
                cmbSelectDormForRoom.ValueMember = "DormitoryId";
                cmbSelectDormForRoom.DataSource = new DataView(this.dbc.DormitoryTable);

                // 호실 추가 시 DormitoryId 자동 입력을 위한 이벤트
                gridRooms.DefaultValuesNeeded += GridRooms_DefaultValuesNeeded;
            }
        }

        // --- [Tab 1] AcademicTerm ---
        private void btnSaveTerm_Click(object sender, EventArgs e)
        {
            // SQL: TermId, Year, TermCode, StartDate, EndDate
            if (dbc.UpdateChanges("AcademicTerm")) MessageBox.Show("학기 저장 완료");
            else MessageBox.Show("저장 실패");
        }

        private void btnDelTerm_Click(object sender, EventArgs e) => DeleteCurrentRow(gridTerms);

        // --- [Tab 2] Dormitory ---
        private void btnSaveDorm_Click(object sender, EventArgs e)
        {
            // SQL: DormitoryId, Name, Gender, Remark
            if (dbc.UpdateChanges("Dormitory")) MessageBox.Show("기숙사 저장 완료");
            else MessageBox.Show("저장 실패");
        }

        private void btnDelDorm_Click(object sender, EventArgs e) => DeleteCurrentRow(gridDormitories);

        // --- [Tab 3] Room ---
        private void cmbSelectDormForRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelectDormForRoom.SelectedValue != null && dbc.RoomTable != null)
            {
                // 선택된 기숙사동의 호실만 필터링
                string dormId = cmbSelectDormForRoom.SelectedValue.ToString();
                // DataRowView 등 캐스팅 문제 방지를 위한 체크
                if (long.TryParse(dormId, out long id))
                {
                    dbc.RoomTable.DefaultView.RowFilter = $"DormitoryId = {id}";
                }
            }
        }

        // 신규 행 추가 시 현재 선택된 기숙사ID 자동 입력
        private void GridRooms_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            if (cmbSelectDormForRoom.SelectedValue != null)
            {
                e.Row.Cells["DormitoryId"].Value = cmbSelectDormForRoom.SelectedValue;
                e.Row.Cells["Capacity"].Value = 2; // 기본값 2인실
            }
        }

        private void btnSaveRoom_Click(object sender, EventArgs e)
        {
            // SQL: RoomId, DormitoryId, RoomNo, Capacity...
            if (dbc.UpdateChanges("Room")) MessageBox.Show("호실 저장 완료");
            else MessageBox.Show("저장 실패");
        }

        private void btnDelRoom_Click(object sender, EventArgs e) => DeleteCurrentRow(gridRooms);

        // 공통 삭제 헬퍼
        private void DeleteCurrentRow(DataGridView grid)
        {
            if (grid.CurrentRow != null && !grid.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("선택한 행을 삭제하시겠습니까?", "확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    grid.Rows.Remove(grid.CurrentRow);
                }
            }
        }
    }
}