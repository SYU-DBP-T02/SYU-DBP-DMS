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
                // 1. 학기 관리 (읽기 전용, 팝업 사용)
                LoadTermGrid();

                // 2. 기숙사동 관리 (그리드 직접 편집)
                gridDormitories.DataSource = this.dbc.DormitoryTable;

                // 3. 호실 관리 (그리드 직접 편집)
                gridRooms.DataSource = this.dbc.RoomTable;

                // 호실 관리 탭의 콤보박스 초기화
                cmbSelectDormForRoom.DisplayMember = "Name";
                cmbSelectDormForRoom.ValueMember = "DormitoryId";
                // 뷰를 사용하여 메인 커서 위치에 영향을 주지 않도록 함
                cmbSelectDormForRoom.DataSource = new DataView(this.dbc.DormitoryTable);

                // 호실 추가 시 자동으로 기숙사ID 입력되도록 이벤트 연결
                gridRooms.DefaultValuesNeeded += GridRooms_DefaultValuesNeeded;
            }
        }

        // --- [Tab 1] 학기 관리 로직 ---

        private void LoadTermGrid()
        {
            if (this.dbc.AcademicTermTable != null)
            {
                // 최신 학기가 위로 오도록 정렬
                this.dbc.AcademicTermTable.DefaultView.Sort = "TermId DESC";
                gridTerms.DataSource = this.dbc.AcademicTermTable.DefaultView;
            }
        }

        // 1-1. 신규 학기 등록
        private void btnTermNew_Click(object sender, EventArgs e)
        {
            using (FormTermPopup popup = new FormTermPopup())
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 중복 방지 체크
                        DataRow[] exist = dbc.AcademicTermTable.Select($"TermId = {popup.TermId}");
                        if (exist.Length > 0)
                        {
                            MessageBox.Show($"이미 존재하는 학기 ID 입니다. ({popup.TermId})\n다른 년도나 학기를 선택하세요.", "중복 오류");
                            return;
                        }

                        DataRow newRow = dbc.AcademicTermTable.NewRow();
                        newRow["TermId"] = popup.TermId;
                        newRow["Year"] = popup.Year;
                        newRow["TermCode"] = popup.TermCode;
                        newRow["StartDate"] = popup.StartDate;
                        newRow["EndDate"] = popup.EndDate;

                        dbc.AcademicTermTable.Rows.Add(newRow);

                        if (dbc.UpdateChanges("AcademicTerm"))
                        {
                            MessageBox.Show("새로운 학기가 등록되었습니다.");
                            LoadTermGrid(); // 정렬 적용을 위해 재로드
                        }
                        else
                        {
                            MessageBox.Show("저장에 실패했습니다. DB 연결을 확인하세요.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("오류 발생: " + ex.Message);
                    }
                }
            }
        }

        // 1-2. 학기 기간 수정
        private void btnTermEdit_Click(object sender, EventArgs e)
        {
            if (gridTerms.SelectedRows.Count == 0)
            {
                MessageBox.Show("수정할 학기를 선택해주세요.");
                return;
            }

            try
            {
                // 선택된 행 데이터 추출
                DataRowView rowView = (DataRowView)gridTerms.SelectedRows[0].DataBoundItem;
                DataRow row = rowView.Row;

                int year = Convert.ToInt32(row["Year"]);
                string code = row["TermCode"].ToString();
                DateTime start = Convert.ToDateTime(row["StartDate"]);
                DateTime end = Convert.ToDateTime(row["EndDate"]);

                // 수정 모드로 팝업 열기 (년도/학기는 수정 불가, 기간만 수정)
                using (FormTermPopup popup = new FormTermPopup(year, code, start, end))
                {
                    if (popup.ShowDialog() == DialogResult.OK)
                    {
                        row["StartDate"] = popup.StartDate;
                        row["EndDate"] = popup.EndDate;

                        if (dbc.UpdateChanges("AcademicTerm"))
                        {
                            MessageBox.Show("학기 기간이 수정되었습니다.");
                            LoadTermGrid();
                        }
                        else
                        {
                            MessageBox.Show("수정 저장 실패");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("오류 발생: " + ex.Message);
            }
        }

        // --- [Tab 2] 기숙사동 관리 로직 ---

        private void btnSaveDorm_Click(object sender, EventArgs e)
        {
            if (dbc.UpdateChanges("Dormitory"))
            {
                MessageBox.Show("기숙사동 정보가 저장되었습니다.");
                // 콤보박스 데이터 갱신 등을 위해 필요 시 재로드 가능
            }
            else
            {
                MessageBox.Show("저장 실패");
            }
        }

        private void btnDelDorm_Click(object sender, EventArgs e)
        {
            DeleteCurrentRow(gridDormitories, "Dormitory");
        }

        // --- [Tab 3] 호실 관리 로직 ---

        private void cmbSelectDormForRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelectDormForRoom.SelectedValue != null && dbc.RoomTable != null)
            {
                string dormIdStr = cmbSelectDormForRoom.SelectedValue.ToString();
                if (long.TryParse(dormIdStr, out long dormId))
                {
                    // 선택한 기숙사의 호실만 보여주기
                    dbc.RoomTable.DefaultView.RowFilter = $"DormitoryId = {dormId}";
                }
            }
        }

        // 새 행 추가 시, 현재 선택된 DormitoryId를 자동으로 채워줌
        private void GridRooms_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            if (cmbSelectDormForRoom.SelectedValue != null)
            {
                e.Row.Cells["DormitoryId"].Value = cmbSelectDormForRoom.SelectedValue;
                e.Row.Cells["Capacity"].Value = 2; // 기본 2인실
            }
        }

        private void btnSaveRoom_Click(object sender, EventArgs e)
        {
            if (dbc.UpdateChanges("Room"))
                MessageBox.Show("호실 정보가 저장되었습니다.");
            else
                MessageBox.Show("저장 실패");
        }

        private void btnDelRoom_Click(object sender, EventArgs e)
        {
            DeleteCurrentRow(gridRooms, "Room");
        }

        // 공통 삭제 헬퍼 메서드
        private void DeleteCurrentRow(DataGridView grid, string tableName)
        {
            if (grid.CurrentRow != null && !grid.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("선택한 행을 삭제하시겠습니까?", "삭제 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        grid.Rows.Remove(grid.CurrentRow);
                        if (dbc.UpdateChanges(tableName))
                        {
                            MessageBox.Show("삭제되었습니다.");
                        }
                        else
                        {
                            MessageBox.Show("삭제 실패 (DB 오류)");
                        }
                    }
                    catch (Exception ex)
                    {
                        
                        MessageBox.Show("삭제 중 오류 발생: " + ex.Message);

                        // tableName 문자열에 따라 각각의 테이블 복구
                        switch (tableName)
                        {
                            case "Dormitory":
                                dbc.DormitoryTable.RejectChanges();
                                break;
                            case "Room":
                                dbc.RoomTable.RejectChanges();
                                break;
                                // 학기 관리 등 다른 테이블이 있다면 추가
                        }
                    }
                }
            }
        }
    }
}