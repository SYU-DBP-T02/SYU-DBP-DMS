using System;
using System.Data;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
    public partial class FormResidencyPopup : Form
    {
        private DBClass dbc = new DBClass();
        private int _studentId;
        private long _residencyId = -1; // -1이면 신규 등록, 아니면 수정
        private bool _isEditMode = false;

        // 생성자 1: 신규 등록용
        public FormResidencyPopup(int studentId, string studentName)
        {
            InitializeComponent();
            _studentId = studentId;
            _isEditMode = false;
            this.Text = $"{studentName} - 입사 이력 등록";

            InitCommon();

            // [추가 로직] 신규 등록 시 현재 학기 자동 고정
            SetCurrentTermForNewEntry();
        }

        // 생성자 2: 수정용
        public FormResidencyPopup(int studentId, string studentName, long residencyId, int termId, string type, DateTime date, string note)
        {
            InitializeComponent();
            _studentId = studentId;
            _residencyId = residencyId;
            _isEditMode = true;
            this.Text = $"{studentName} - 입사 이력 수정";

            InitCommon();

            // 데이터 매핑
            cmbTerm.SelectedValue = termId;
            cmbType.SelectedItem = type;
            dtpDate.Value = date;
            txtNote.Text = note;

            // 수정 모드에서는 학기 변경 가능 (기본값)
            cmbTerm.Enabled = true;
        }

        private void InitCommon()
        {
            dbc.DB_Open();
            LoadTermCombo();

            cmbType.Items.Clear();
            cmbType.Items.Add("신규");
            cmbType.Items.Add("재입사");
            if (cmbType.Items.Count > 0) cmbType.SelectedIndex = 0;
        }

        private void LoadTermCombo()
        {
            try
            {
                // StartDate를 가져와서 학기 선택 시 날짜 자동 세팅에 활용
                string sql = "SELECT TermId, Year || '-' || TermCode AS TermName, StartDate FROM AcademicTerm ORDER BY Year DESC, TermCode DESC";
                DataTable dt = dbc.DB_ExecuteReader(sql);

                cmbTerm.DisplayMember = "TermName";
                cmbTerm.ValueMember = "TermId";
                cmbTerm.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("학기 로드 실패: " + ex.Message);
            }
        }

        // [신규 기능] 현재 날짜 기준 학기 자동 선택 및 UI 잠금
        private void SetCurrentTermForNewEntry()
        {
            try
            {
                // 오늘 날짜가 포함된 학기 조회
                string sql = "SELECT TermId FROM AcademicTerm WHERE TRUNC(SYSDATE) BETWEEN StartDate AND EndDate";
                DataTable dt = dbc.DB_ExecuteReader(sql);

                if (dt.Rows.Count > 0)
                {
                    int currentTermId = Convert.ToInt32(dt.Rows[0]["TermId"]);

                    // 콤보박스 값 설정
                    cmbTerm.SelectedValue = currentTermId;

                    // 사용자 변경 불가 처리
                    cmbTerm.Enabled = false;
                }
                else
                {
                    // A안: 해당하는 학기가 없으면 사용자가 직접 선택하도록 활성화
                    cmbTerm.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("현재 학기 조회 실패: " + ex.Message);
                cmbTerm.Enabled = true; // 오류 시 안전하게 활성화
            }
        }

        private void cmbTerm_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 신규 등록일 때만 학기 시작일로 날짜 자동 변경 (수정 모드일 땐 기존 데이터 유지)
            // 단, 신규 등록 시 학기가 고정(Disabled)되어 있어도 내부적으로 값이 세팅될 때 이 이벤트가 발생함
            if (!_isEditMode && cmbTerm.SelectedItem is DataRowView row)
            {
                if (row["StartDate"] != DBNull.Value)
                {
                    dtpDate.Value = Convert.ToDateTime(row["StartDate"]);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbTerm.SelectedValue == null)
            {
                MessageBox.Show("학기를 선택해주세요.");
                return;
            }

            int termId = Convert.ToInt32(cmbTerm.SelectedValue);
            string type = cmbType.SelectedItem.ToString();
            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            string note = txtNote.Text;

            try
            {
                if (!_isEditMode)
                {
                    // [INSERT]
                    // 중복 체크
                    string checkSql = $"SELECT COUNT(*) FROM StudentTermResidency WHERE StudentId={_studentId} AND TermId={termId}";
                    DataTable dtCheck = dbc.DB_ExecuteReader(checkSql);
                    if (Convert.ToInt32(dtCheck.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("해당 학기에 이미 입사 이력이 존재합니다.");
                        return;
                    }

                    string idSql = "SELECT NVL(MAX(StudentTermResidencyId), 0) + 1 FROM StudentTermResidency";
                    long newId = Convert.ToInt64(dbc.DB_ExecuteReader(idSql).Rows[0][0]);

                    string sql = $@"
                        INSERT INTO StudentTermResidency (StudentTermResidencyId, StudentId, TermId, AdmissionType, AdmissionDate, Note, CreatedAt)
                        VALUES ({newId}, {_studentId}, {termId}, '{type}', TO_DATE('{date}','YYYY-MM-DD'), '{note}', SYSDATE)";

                    dbc.DB_ExecuteNonQuery(sql);
                }
                else
                {
                    // [UPDATE]
                    string sql = $@"
                        UPDATE StudentTermResidency
                        SET TermId = {termId},
                            AdmissionType = '{type}',
                            AdmissionDate = TO_DATE('{date}','YYYY-MM-DD'),
                            Note = '{note}',
                            UpdatedAt = SYSDATE
                        WHERE StudentTermResidencyId = {_residencyId}";

                    dbc.DB_ExecuteNonQuery(sql);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("저장 중 오류 발생: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}