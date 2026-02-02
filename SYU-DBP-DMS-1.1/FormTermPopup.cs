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

        private bool isEditMode = false;

        public FormTermPopup()
        {
            InitializeComponent();
            UpdatePreview();
        }

        public FormTermPopup(int year, string termCode, DateTime start, DateTime end) : this()
        {
            isEditMode = true;
            numYear.Value = year;
            dtpStart.Value = start;
            dtpEnd.Value = end;

            switch (termCode)
            {
                case "S1": cmbSemester.SelectedIndex = 0; break;
                case "SUM": cmbSemester.SelectedIndex = 1; break;
                case "S2": cmbSemester.SelectedIndex = 2; break;
                case "WIN": cmbSemester.SelectedIndex = 3; break;
            }

            numYear.Enabled = false;
            cmbSemester.Enabled = false;
        }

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

            switch (cmbSemester.SelectedIndex)
            {
                case 0: suffix = 1; code = "S1"; break;
                case 1: suffix = 2; code = "SUM"; break;
                case 2: suffix = 3; code = "S2"; break;
                case 3: suffix = 4; code = "WIN"; break;
                default: suffix = 1; code = "S1"; break;
            }

            id = year * 100 + suffix;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtpStart.Value > dtpEnd.Value)
            {
                MessageBox.Show("종료일이 시작일보다 빠를 수 없습니다.");
                this.DialogResult = DialogResult.None;
                return;
            }

            CalculateTermInfo(out int id, out string code);
            this.Year = (int)numYear.Value;
            this.TermId = id;
            this.TermCode = code;
            this.StartDate = dtpStart.Value.Date;
            this.EndDate = dtpEnd.Value.Date;
        }
    }
}