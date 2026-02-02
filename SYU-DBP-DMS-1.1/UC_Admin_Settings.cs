using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // 추가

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
                LoadTermGrid();
                LoadDormitoryGrid();
                LoadDormitoryCombo();
            }
        }

        #region [1] 학기(Term) 관리 로직

        private void LoadTermGrid()
        {
            try
            {
                string sql = "SELECT TermId, Year, TermCode, StartDate, EndDate FROM AcademicTerm ORDER BY TermId DESC";
                DataTable dt = dbc.DB_ExecuteReader(sql);
                gridTerms.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void tsmiTermAdd_Click(object sender, EventArgs e)
        {
            using (FormTermPopup popup = new FormTermPopup())
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // [수정] 매개변수화 (중복 체크)
                        string checkSql = "SELECT COUNT(*) FROM AcademicTerm WHERE TermId = :termId";
                        OracleParameter[] checkParams = { new OracleParameter("termId", popup.TermId) };
                        DataTable dtCheck = dbc.DB_ExecuteReader(checkSql, checkParams);

                        if (Convert.ToInt32(dtCheck.Rows[0][0]) > 0)
                        {
                            MessageBox.Show("이미 존재하는 학기 ID입니다.");
                            return;
                        }

                        // [수정] 매개변수화 (INSERT) - 날짜 타입 직접 사용
                        string sql = @"INSERT INTO AcademicTerm (TermId, Year, TermCode, StartDate, EndDate)
                                        VALUES (:termId, :year, :termCode, :startDate, :endDate)";

                        OracleParameter[] insertParams = {
                            new OracleParameter("termId", popup.TermId),
                            new OracleParameter("year", popup.Year),
                            new OracleParameter("termCode", popup.TermCode),
                            new OracleParameter("startDate", OracleDbType.Date) { Value = popup.StartDate },
                            new OracleParameter("endDate", OracleDbType.Date) { Value = popup.EndDate }
                        };

                        dbc.DB_ExecuteNonQuery(sql, insertParams);
                        LoadTermGrid();
                    }
                    catch (Exception ex) { MessageBox.Show("등록 오류: " + ex.Message); }
                }
            }
        }

        private void tsmiTermEdit_Click(object sender, EventArgs e)
        {
            if (gridTerms.CurrentRow == null) return;
            DataGridViewRow row = gridTerms.CurrentRow;

            int year = Convert.ToInt32(row.Cells["Year"].Value);
            string code = row.Cells["TermCode"].Value.ToString();
            DateTime start = Convert.ToDateTime(row.Cells["StartDate"].Value);
            DateTime end = Convert.ToDateTime(row.Cells["EndDate"].Value);
            int termId = Convert.ToInt32(row.Cells["TermId"].Value);

            using (FormTermPopup popup = new FormTermPopup(year, code, start, end))
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    // [수정] 매개변수화 UPDATE
                    string sql = @"UPDATE AcademicTerm 
                                    SET StartDate = :startDate,
                                        EndDate = :endDate
                                    WHERE TermId = :termId";

                    OracleParameter[] parameters = {
                        new OracleParameter("startDate", OracleDbType.Date) { Value = popup.StartDate },
                        new OracleParameter("endDate", OracleDbType.Date) { Value = popup.EndDate },
                        new OracleParameter("termId", termId)
                    };

                    dbc.DB_ExecuteNonQuery(sql, parameters);
                    LoadTermGrid();
                }
            }
        }

        private void tsmiTermDel_Click(object sender, EventArgs e)
        {
            if (gridTerms.CurrentRow == null) return;
            if (MessageBox.Show("삭제하시겠습니까?", "확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int termId = Convert.ToInt32(gridTerms.CurrentRow.Cells["TermId"].Value);
                // [수정] 매개변수화 DELETE
                string sql = "DELETE FROM AcademicTerm WHERE TermId = :termId";
                dbc.DB_ExecuteNonQuery(sql, new OracleParameter[] { new OracleParameter("termId", termId) });
                LoadTermGrid();
            }
        }

        #endregion

        #region [2] 기숙사동(Dormitory) 관리 로직

        private void LoadDormitoryGrid()
        {
            string sql = "SELECT DormitoryId, Name, Gender, Remark FROM Dormitory ORDER BY Name";
            gridDormitories.DataSource = dbc.DB_ExecuteReader(sql);
        }

        private void tsmiDormAdd_Click(object sender, EventArgs e)
        {
            using (FormDormitoryPopup popup = new FormDormitoryPopup())
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    LoadDormitoryGrid();
                    LoadDormitoryCombo();
                }
            }
        }

        private void tsmiDormEdit_Click(object sender, EventArgs e)
        {
            if (gridDormitories.CurrentRow == null) return;
            DataGridViewRow row = gridDormitories.CurrentRow;

            int id = Convert.ToInt32(row.Cells["DormitoryId"].Value);
            string name = row.Cells["Name"].Value.ToString();
            string gen = row.Cells["Gender"].Value.ToString();
            string rem = row.Cells["Remark"].Value.ToString();

            using (FormDormitoryPopup popup = new FormDormitoryPopup(id, name, gen, rem))
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    LoadDormitoryGrid();
                    LoadDormitoryCombo();
                }
            }
        }

        private void tsmiDormDel_Click(object sender, EventArgs e)
        {
            if (gridDormitories.CurrentRow == null) return;
            if (MessageBox.Show("정말 삭제하시겠습니까?\n(해당 동의 호실 정보도 문제될 수 있음)", "확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(gridDormitories.CurrentRow.Cells["DormitoryId"].Value);
                try
                {
                    // [수정] 매개변수화 DELETE
                    string sql = "DELETE FROM Dormitory WHERE DormitoryId = :id";
                    dbc.DB_ExecuteNonQuery(sql, new OracleParameter[] { new OracleParameter("id", id) });
                    LoadDormitoryGrid();
                    LoadDormitoryCombo();
                }
                catch (Exception ex) { MessageBox.Show("삭제 불가 (참조 데이터 존재): " + ex.Message); }
            }
        }

        #endregion

        #region [3] 호실(Room) 관리 로직

        private void LoadDormitoryCombo()
        {
            try
            {
                string sql = "SELECT DormitoryId, Name FROM Dormitory ORDER BY Name";
                DataTable dt = dbc.DB_ExecuteReader(sql);

                cmbDormitoryFilter.SelectedIndexChanged -= cmbDormitoryFilter_SelectedIndexChanged;

                cmbDormitoryFilter.DisplayMember = "Name";
                cmbDormitoryFilter.ValueMember = "DormitoryId";
                cmbDormitoryFilter.DataSource = dt;

                cmbDormitoryFilter.SelectedIndexChanged += cmbDormitoryFilter_SelectedIndexChanged;

                if (cmbDormitoryFilter.Items.Count > 0)
                {
                    cmbDormitoryFilter.SelectedIndex = 0;
                    LoadRoomGrid(Convert.ToInt64(cmbDormitoryFilter.SelectedValue));
                }
            }
            catch { }
        }

        private void cmbDormitoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDormitoryFilter.SelectedValue != null &&
                long.TryParse(cmbDormitoryFilter.SelectedValue.ToString(), out long dormId))
            {
                LoadRoomGrid(dormId);
            }
        }

        private void LoadRoomGrid(long dormId)
        {
            // [수정] 매개변수화 SELECT
            string sql = "SELECT RoomId, DormitoryId, RoomNo, Capacity, Remark FROM Room WHERE DormitoryId = :dormId ORDER BY RoomNo";
            OracleParameter[] parameters = { new OracleParameter("dormId", dormId) };

            DataTable dt = dbc.DB_ExecuteReader(sql, parameters);
            gridRooms.DataSource = dt;

            if (gridRooms.Columns.Contains("RoomId")) gridRooms.Columns["RoomId"].Visible = false;
            if (gridRooms.Columns.Contains("DormitoryId")) gridRooms.Columns["DormitoryId"].Visible = false;
        }

        private void tsmiRoomAdd_Click(object sender, EventArgs e)
        {
            using (FormRoomPopup popup = new FormRoomPopup())
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    if (cmbDormitoryFilter.SelectedValue != null)
                        LoadRoomGrid(Convert.ToInt64(cmbDormitoryFilter.SelectedValue));
                }
            }
        }

        private void tsmiRoomEdit_Click(object sender, EventArgs e)
        {
            if (gridRooms.CurrentRow == null) return;
            DataGridViewRow row = gridRooms.CurrentRow;

            long rId = Convert.ToInt64(row.Cells["RoomId"].Value);
            long dId = Convert.ToInt64(row.Cells["DormitoryId"].Value);
            string rNo = row.Cells["RoomNo"].Value.ToString();
            int cap = Convert.ToInt32(row.Cells["Capacity"].Value);
            string rem = row.Cells["Remark"].Value.ToString();

            using (FormRoomPopup popup = new FormRoomPopup(rId, dId, rNo, cap, rem))
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    LoadRoomGrid(dId);
                }
            }
        }

        private void tsmiRoomDel_Click(object sender, EventArgs e)
        {
            if (gridRooms.CurrentRow == null) return;
            if (MessageBox.Show("삭제하시겠습니까?", "확인", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                long rId = Convert.ToInt64(gridRooms.CurrentRow.Cells["RoomId"].Value);
                long dId = Convert.ToInt64(gridRooms.CurrentRow.Cells["DormitoryId"].Value);

                // [수정] 매개변수화 DELETE
                string sql = "DELETE FROM Room WHERE RoomId = :rId";
                dbc.DB_ExecuteNonQuery(sql, new OracleParameter[] { new OracleParameter("rId", rId) });

                LoadRoomGrid(dId);
            }
        }

        #endregion
    }
}