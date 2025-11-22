namespace SYU_DBP_DMS_1_1
{
    partial class UC_Assignment_Status
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblDormitory;
        private System.Windows.Forms.ComboBox cmbDormitory;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flowStatusPanel;
        private System.Windows.Forms.Label lblLegend;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDormitory = new System.Windows.Forms.Label();
            this.cmbDormitory = new System.Windows.Forms.ComboBox();
            this.lblLegend = new System.Windows.Forms.Label();
            this.flowStatusPanel = new System.Windows.Forms.FlowLayoutPanel();

            this.panelTop.SuspendLayout();
            this.SuspendLayout();

            // UC_Assignment_Status
            this.Size = new System.Drawing.Size(1000, 700);

            // --- Panel Top ---
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 80;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblDormitory);
            this.panelTop.Controls.Add(this.cmbDormitory);
            this.panelTop.Controls.Add(this.lblLegend);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Text = "기숙사생 생활관 현황 조회";

            this.lblDormitory.AutoSize = true;
            this.lblDormitory.Location = new System.Drawing.Point(20, 50);
            this.lblDormitory.Text = "기숙사동:";

            this.cmbDormitory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDormitory.Location = new System.Drawing.Point(100, 47);
            this.cmbDormitory.Width = 200;
            this.cmbDormitory.SelectedIndexChanged += new System.EventHandler(this.cmbDormitory_SelectedIndexChanged);

            this.lblLegend.AutoSize = true;
            this.lblLegend.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold);
            this.lblLegend.ForeColor = System.Drawing.Color.DimGray;
            this.lblLegend.Location = new System.Drawing.Point(330, 50);
            this.lblLegend.Text = "범례: ■재실(회색)  ■외박(노랑)  ■미귀가(빨강)";

            // --- Flow Panel ---
            this.flowStatusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowStatusPanel.AutoScroll = true;
            this.flowStatusPanel.BackColor = System.Drawing.Color.White;
            this.flowStatusPanel.Padding = new System.Windows.Forms.Padding(10);

            this.Controls.Add(this.flowStatusPanel);
            this.Controls.Add(this.panelTop);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}