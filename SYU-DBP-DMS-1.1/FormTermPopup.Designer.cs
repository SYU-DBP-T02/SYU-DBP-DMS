namespace SYU_DBP_DMS_1_1
{
    partial class FormTermPopup
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.ComboBox cmbSemester;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblTilde;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblPreview; // ID 미리보기용
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblYear = new System.Windows.Forms.Label();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.lblSemester = new System.Windows.Forms.Label();
            this.cmbSemester = new System.Windows.Forms.ComboBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblTilde = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblPreview = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            this.SuspendLayout();

            // 폼 설정
            this.Text = "학기 정보 입력";
            this.Size = new System.Drawing.Size(400, 350);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // 년도
            this.lblYear.Location = new System.Drawing.Point(30, 30);
            this.lblYear.Text = "년도 (Year):";
            this.lblYear.AutoSize = true;

            this.numYear.Location = new System.Drawing.Point(140, 28);
            this.numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.numYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numYear.Value = new decimal(new int[] { 2025, 0, 0, 0 });
            this.numYear.Width = 100;
            this.numYear.ValueChanged += new System.EventHandler(this.InputChanged);

            // 학기 구분
            this.lblSemester.Location = new System.Drawing.Point(30, 70);
            this.lblSemester.Text = "학기 구분:";
            this.lblSemester.AutoSize = true;

            this.cmbSemester.Location = new System.Drawing.Point(140, 68);
            this.cmbSemester.Width = 150;
            this.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSemester.Items.AddRange(new object[] { "1학기", "여름학기", "2학기", "겨울학기" });
            this.cmbSemester.SelectedIndex = 0;
            this.cmbSemester.SelectedIndexChanged += new System.EventHandler(this.InputChanged);

            // 기간
            this.lblPeriod.Location = new System.Drawing.Point(30, 110);
            this.lblPeriod.Text = "학기 기간:";
            this.lblPeriod.AutoSize = true;

            this.dtpStart.Location = new System.Drawing.Point(140, 110);
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Width = 110;

            this.lblTilde.Location = new System.Drawing.Point(160, 140);
            this.lblTilde.Text = "~";
            this.lblTilde.AutoSize = true;

            this.dtpEnd.Location = new System.Drawing.Point(140, 160);
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Width = 110;

            // 미리보기 라벨
            this.lblPreview.Location = new System.Drawing.Point(30, 200);
            this.lblPreview.Size = new System.Drawing.Size(320, 40);
            this.lblPreview.ForeColor = System.Drawing.Color.Blue;
            this.lblPreview.Text = "생성될 정보: 202501 (S1)";
            this.lblPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // 버튼
            this.btnSave.Text = "확인";
            this.btnSave.Location = new System.Drawing.Point(90, 260);
            this.btnSave.Size = new System.Drawing.Size(90, 35);
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "취소";
            this.btnCancel.Location = new System.Drawing.Point(200, 260);
            this.btnCancel.Size = new System.Drawing.Size(90, 35);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.numYear);
            this.Controls.Add(this.lblSemester);
            this.Controls.Add(this.cmbSemester);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.lblTilde);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.lblPreview);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}