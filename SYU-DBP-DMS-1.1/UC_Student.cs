using System;
using System.Collections.Generic; // List
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.DataAccess.Client; // 추가

namespace SYU_DBP_DMS_1_1
{
    public partial class UC_Student : UserControl
    {
        private DBClass dbc;

        public UC_Student()
        {
            InitializeComponent();
        }

        public void Init(DBClass db)
        {
            this.dbc = db;

            cmbStatus.SelectedIndex = 0;
            cmbGender.SelectedIndex = 0;

            LoadStudentGrid();
        }

        #region [좌측] 학생 기본 정보 관리

        // [수정] 매개변수 지원
        public void LoadStudentGrid(string whereSql = "", OracleParameter[] parameters = null)
        {
            try
            {
                string sql = "SELECT StudentId, StudentNo, Name, Gender, Department, Phone, Status, Remark FROM Student ";
                if (!string.IsNullOrEmpty(whereSql))
                {
                    sql += " WHERE " + whereSql;
                }
                sql += " ORDER BY StudentNo ASC";

                DataTable dt = dbc.DB_ExecuteReader(sql, parameters);
                gridStudents.DataSource = dt;

                if (gridStudents.Columns.Contains("StudentId")) gridStudents.Columns["StudentId"].Visible = false;
                if (gridStudents.Columns.Contains("Remark")) gridStudents.Columns["Remark"].Visible = false;

                gridStudents.Columns["StudentNo"].HeaderText = "학번";
                gridStudents.Columns["Name"].HeaderText = "이름";
                gridStudents.Columns["Gender"].HeaderText = "성별";
                gridStudents.Columns["Department"].HeaderText = "학과";
                gridStudents.Columns["Phone"].HeaderText = "전화번호";
                gridStudents.Columns["Status"].HeaderText = "상태";
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 목록 조회 오류: " + ex.Message);
            }
        }

        private void btnSearchStudent_Click(object sender, EventArgs e)
        {
            List<string> conditions = new List<string>();
            List<OracleParameter> pList = new List<OracleParameter>();

            if (!string.IsNullOrEmpty(txtSearchStudentName.Text.Trim()))
            {
                conditions.Add("Name LIKE :name");
                pList.Add(new OracleParameter("name", "%" + txtSearchStudentName.Text.Trim() + "%"));
            }

            if (!string.IsNullOrEmpty(txtSearchStudentNumber.Text.Trim()))
            {
                conditions.Add("StudentNo LIKE :sNo");
                pList.Add(new OracleParameter("sNo", "%" + txtSearchStudentNumber.Text.Trim() + "%"));
            }

            string whereClause = conditions.Count > 0 ? string.Join(" AND ", conditions.ToArray()) : "";
            LoadStudentGrid(whereClause, pList.ToArray());
        }

        private void gridStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = gridStudents.Rows[e.RowIndex];

                txtStudentId.Text = row.Cells["StudentId"].Value.ToString();
                txtStudentNo.Text = row.Cells["StudentNo"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();

                string gender = row.Cells["Gender"].Value.ToString();
                cmbGender.SelectedItem = (gender == "M") ? "M" : "F";

                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtDepartment.Text = row.Cells["Department"].Value.ToString();

                string status = row.Cells["Status"].Value.ToString();
                if (cmbStatus.Items.Contains(status)) cmbStatus.SelectedItem = status;

                txtStudentRemark.Text = row.Cells["Remark"].Value.ToString();

                if (int.TryParse(txtStudentId.Text, out int studentId))
                {
                    LoadResidencyHistory(studentId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("정보 로드 실패: " + ex.Message);
            }
        }

        private void btnNewStudent_Click(object sender, EventArgs e)
        {
            txtStudentId.Text = "[자동 생성]";
            txtStudentNo.Text = "";
            txtName.Text = "";
            cmbGender.SelectedIndex = 0;
            txtPhone.Text = "";
            txtDepartment.Text = "";
            cmbStatus.SelectedIndex = 0;
            txtStudentRemark.Text = "";
            txtStudentNo.Focus();

            gridResidency.DataSource = null;
        }

        private void btnSaveStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudentNo.Text) || string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("학번과 이름은 필수입니다.");
                return;
            }

            string sNo = txtStudentNo.Text;
            string sName = txtName.Text;
            string sGen = cmbGender.SelectedItem?.ToString() ?? "M";
            string sPhone = txtPhone.Text;
            string sDept = txtDepartment.Text;
            string sStat = cmbStatus.SelectedItem?.ToString() ?? "입사";
            string sRem = txtStudentRemark.Text;

            try
            {
                if (txtStudentId.Text == "[자동 생성]")
                {
                    // ID 채번
                    string idSql = "SELECT NVL(MAX(StudentId), 0) + 1 FROM Student";
                    DataTable dtId = dbc.DB_ExecuteReader(idSql);
                    int newId = Convert.ToInt32(dtId.Rows[0][0]);

                    // [수정] 매개변수화 INSERT
                    string insertSql = @"
                        INSERT INTO Student (StudentId, StudentNo, Name, Gender, Department, Phone, Status, Remark, CreatedAt, IsDeleted)
                        VALUES (:newId, :sNo, :sName, :sGen, :sDept, :sPhone, :sStat, :sRem, SYSDATE, 0)";

                    OracleParameter[] pInsert = {
                        new OracleParameter("newId", newId),
                        new OracleParameter("sNo", sNo),
                        new OracleParameter("sName", sName),
                        new OracleParameter("sGen", sGen),
                        new OracleParameter("sDept", sDept),
                        new OracleParameter("sPhone", sPhone),
                        new OracleParameter("sStat", sStat),
                        new OracleParameter("sRem", sRem)
                    };

                    dbc.DB_ExecuteNonQuery(insertSql, pInsert);
                    MessageBox.Show("학생 정보가 등록되었습니다.");
                }
                else
                {
                    // [수정] 매개변수화 UPDATE
                    int id = Convert.ToInt32(txtStudentId.Text);
                    string updateSql = @"
                        UPDATE Student
                        SET StudentNo = :sNo, Name = :sName, Gender = :sGen, 
                            Department = :sDept, Phone = :sPhone, Status = :sStat, 
                            Remark = :sRem, UpdatedAt = SYSDATE
                        WHERE StudentId = :id";

                    OracleParameter[] pUpdate = {
                        new OracleParameter("sNo", sNo),
                        new OracleParameter("sName", sName),
                        new OracleParameter("sGen", sGen),
                        new OracleParameter("sDept", sDept),
                        new OracleParameter("sPhone", sPhone),
                        new OracleParameter("sStat", sStat),
                        new OracleParameter("sRem", sRem),
                        new OracleParameter("id", id)
                    };

                    dbc.DB_ExecuteNonQuery(updateSql, pUpdate);
                    MessageBox.Show("학생 정보가 수정되었습니다.");
                }
                LoadStudentGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("학생 저장 오류: " + ex.Message);
            }
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (txtStudentId.Text == "[자동 생성]") return;

            if (MessageBox.Show("학생을 삭제하시겠습니까?\n관련된 입사, 배정, 외박 기록이 모두 삭제됩니다.", "삭제 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtStudentId.Text);
                    OracleParameter[] p = { new OracleParameter("id", id) };

                    // [수정] 매개변수화 DELETE (순차 실행 - 트랜잭션 X)
                    // 서브쿼리 내의 매개변수는 OracleCommand 레벨에서 바인딩됨
                    dbc.DB_ExecuteNonQuery("DELETE FROM RoomAssignment WHERE StudentTermResidencyId IN (SELECT StudentTermResidencyId FROM StudentTermResidency WHERE StudentId = :id)", p);
                    dbc.DB_ExecuteNonQuery("DELETE FROM StudentTermResidency WHERE StudentId = :id", p);
                    dbc.DB_ExecuteNonQuery("DELETE FROM DailyLeaveExemption WHERE StudentId = :id", p);
                    dbc.DB_ExecuteNonQuery("DELETE FROM Attendance WHERE StudentId = :id", p);
                    dbc.DB_ExecuteNonQuery("DELETE FROM Student WHERE StudentId = :id", p);

                    MessageBox.Show("삭제되었습니다.");
                    LoadStudentGrid();
                    btnNewStudent_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("삭제 중 오류: " + ex.Message);
                }
            }
        }

        #endregion

        #region [우측] 입사 이력 관리

        private void LoadResidencyHistory(int studentId)
        {
            try
            {
                // [수정] 매개변수화
                string sql = @"
                    SELECT 
                        STR.StudentTermResidencyId,
                        STR.TermId,
                        T.Year || '-' || T.TermCode AS TermName,
                        STR.AdmissionType,
                        STR.AdmissionDate,
                        STR.Note
                    FROM StudentTermResidency STR
                    JOIN AcademicTerm T ON STR.TermId = T.TermId
                    WHERE STR.StudentId = :id
                    ORDER BY T.Year DESC, T.TermCode DESC";

                DataTable dt = dbc.DB_ExecuteReader(sql, new OracleParameter[] { new OracleParameter("id", studentId) });
                gridResidency.DataSource = dt;

                if (gridResidency.Columns.Contains("StudentTermResidencyId")) gridResidency.Columns["StudentTermResidencyId"].Visible = false;
                if (gridResidency.Columns.Contains("TermId")) gridResidency.Columns["TermId"].Visible = false;

                gridResidency.Columns["TermName"].HeaderText = "학기";
                gridResidency.Columns["AdmissionType"].HeaderText = "구분";
                gridResidency.Columns["AdmissionDate"].HeaderText = "입사일";
                gridResidency.Columns["Note"].HeaderText = "비고";

                gridResidency.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                gridResidency.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                gridResidency.RowHeadersVisible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("이력 조회 실패: " + ex.Message);
            }
        }

        private void tsmiAddResidency_Click(object sender, EventArgs e)
        {
            if (txtStudentId.Text == "[자동 생성]" || string.IsNullOrEmpty(txtStudentId.Text))
            {
                MessageBox.Show("먼저 좌측 목록에서 학생을 선택해주세요.");
                return;
            }

            int studentId = Convert.ToInt32(txtStudentId.Text);
            string studentName = txtName.Text;

            using (FormResidencyPopup popup = new FormResidencyPopup(studentId, studentName))
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("등록되었습니다.");
                    LoadResidencyHistory(studentId);
                }
            }
        }

        private void tsmiEditResidency_Click(object sender, EventArgs e)
        {
            if (gridResidency.CurrentRow == null)
            {
                MessageBox.Show("수정할 이력을 선택해주세요.");
                return;
            }

            int studentId = Convert.ToInt32(txtStudentId.Text);
            string studentName = txtName.Text;

            DataGridViewRow row = gridResidency.CurrentRow;
            long residencyId = Convert.ToInt64(row.Cells["StudentTermResidencyId"].Value);
            int termId = Convert.ToInt32(row.Cells["TermId"].Value);
            string type = row.Cells["AdmissionType"].Value.ToString();
            DateTime date = Convert.ToDateTime(row.Cells["AdmissionDate"].Value);
            string note = row.Cells["Note"].Value.ToString();

            using (FormResidencyPopup popup = new FormResidencyPopup(studentId, studentName, residencyId, termId, type, date, note))
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("수정되었습니다.");
                    LoadResidencyHistory(studentId);
                }
            }
        }

        private void tsmiDeleteResidency_Click(object sender, EventArgs e)
        {
            if (gridResidency.CurrentRow == null)
            {
                MessageBox.Show("삭제할 이력을 선택해주세요.");
                return;
            }

            long residencyId = Convert.ToInt64(gridResidency.CurrentRow.Cells["StudentTermResidencyId"].Value);

            if (MessageBox.Show("선택한 입사 이력을 정말 삭제하시겠습니까?", "삭제 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // [수정] 매개변수화 DELETE
                    string sql = "DELETE FROM StudentTermResidency WHERE StudentTermResidencyId = :id";
                    dbc.DB_ExecuteNonQuery(sql, new OracleParameter[] { new OracleParameter("id", residencyId) });

                    MessageBox.Show("삭제되었습니다.");

                    if (int.TryParse(txtStudentId.Text, out int studentId))
                    {
                        LoadResidencyHistory(studentId);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("삭제 실패 (이미 방 배정이 된 이력은 삭제할 수 없습니다): " + ex.Message);
                }
            }
        }

        #endregion
    }
}