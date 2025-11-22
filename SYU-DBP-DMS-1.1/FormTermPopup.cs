using System;
using System.Windows.Forms;

namespace SYU_DBP_DMS_1_1
{
    public partial class FormTermPopup : Form
    {
        // 외부에서 가져갈 속성들
        public int Year { get; private set; }
        public string TermCode { get; private set; }
        public int TermId { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        // 수정 모드일 때 기존 키값 보호용
        private bool isEditMode = false;

        public FormTermPopup()
        {
            InitializeComponent();
            UpdatePreview();
        }

        // 수정 시 호출되는 생성자
        public FormTermPopup(int year, string termCode, DateTime start, DateTime end) : this()
        {
            isEditMode = true;
            numYear.Value = year;
            dtpStart.Value = start;
            dtpEnd.Value = end;

            // TermCode 역매핑 (S1 -> 콤보박스 인덱스 0)
            switch (termCode)
            {
                case "S1": cmbSemester.SelectedIndex = 0; break;
                case "SUM": cmbSemester.SelectedIndex = 1; break;
                case "S2": cmbSemester.SelectedIndex = 2; break;
                case "WIN": cmbSemester.SelectedIndex = 3; break;
            }

            // 수정 시에는 키값(년도, 학기) 변경 불가하도록 막음 (무결성 유지)
            numYear.Enabled = false;
            cmbSemester.Enabled = false;
        }

        // 입력값 변경 시 미리보기 업데이트
        private void InputChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            CalculateTermInfo(out int id, out string code);
            lblPreview.Text = $"[생성 예정 정보]\nID: {id} / Code: {code}";
        }

        private void CalculateTermInfo(out int id, out string code)
        {
            int year = (int)numYear.Value;
            int suffix = 0;
            code = "";

            // 콤보박스 순서: 1학기, 여름, 2학기, 겨울
            switch (cmbSemester.SelectedIndex)
            {
                case 0: suffix = 1; code = "S1"; break;
                case 1: suffix = 2; code = "SUM"; break;
                case 2: suffix = 3; code = "S2"; break;
                case 3: suffix = 4; code = "WIN"; break;
                default: suffix = 1; code = "S1"; break;
            }

            // 예: 2025 * 100 + 1 = 202501
            id = year * 100 + suffix;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtpStart.Value > dtpEnd.Value)
            {
                MessageBox.Show("종료일이 시작일보다 빠를 수 없습니다.");
                this.DialogResult = DialogResult.None; // 닫기 방지
                return;
            }

            // 최종 값 세팅
            CalculateTermInfo(out int id, out string code);
            this.Year = (int)numYear.Value;
            this.TermId = id;
            this.TermCode = code;
            this.StartDate = dtpStart.Value.Date;
            this.EndDate = dtpEnd.Value.Date;
        }
    }
}