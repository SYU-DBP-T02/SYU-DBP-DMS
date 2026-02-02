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
        private System.Windows.Forms.Label lblDate; // 신규 추가

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDormitory = new System.Windows.Forms.Label();
            this.cmbDormitory = new System.Windows.Forms.ComboBox();
            this.lblLegend = new System.Windows.Forms.Label();
            this.flowStatusPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblDate);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblDormitory);
            this.panelTop.Controls.Add(this.cmbDormitory);
            this.panelTop.Controls.Add(this.lblLegend);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 80);
            this.panelTop.TabIndex = 1;
            // 
            // lblDate
            // 
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDate.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDate.Location = new System.Drawing.Point(700, 15);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(280, 25);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "YYYY-MM-DD";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(302, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "기숙사생 생활관 현황 조회";
            // 
            // lblDormitory
            // 
            this.lblDormitory.AutoSize = true;
            this.lblDormitory.Location = new System.Drawing.Point(20, 50);
            this.lblDormitory.Name = "lblDormitory";
            this.lblDormitory.Size = new System.Drawing.Size(86, 18);
            this.lblDormitory.TabIndex = 1;
            this.lblDormitory.Text = "기숙사동:";
            // 
            // cmbDormitory
            // 
            this.cmbDormitory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDormitory.Location = new System.Drawing.Point(112, 47);
            this.cmbDormitory.Name = "cmbDormitory";
            this.cmbDormitory.Size = new System.Drawing.Size(200, 26);
            this.cmbDormitory.TabIndex = 2;
            this.cmbDormitory.SelectedIndexChanged += new System.EventHandler(this.cmbDormitory_SelectedIndexChanged);
            // 
            // lblLegend
            // 
            this.lblLegend.AutoSize = true;
            this.lblLegend.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold);
            this.lblLegend.ForeColor = System.Drawing.Color.DimGray;
            this.lblLegend.Location = new System.Drawing.Point(340, 50);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Size = new System.Drawing.Size(428, 18);
            this.lblLegend.TabIndex = 3;
            this.lblLegend.Text = "범례: ■재실(회색)  ■외박(노랑)  ■미귀가(빨강)";
            // 
            // flowStatusPanel
            // 
            this.flowStatusPanel.AutoScroll = true;
            this.flowStatusPanel.BackColor = System.Drawing.Color.White;
            this.flowStatusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowStatusPanel.Location = new System.Drawing.Point(0, 80);
            this.flowStatusPanel.Name = "flowStatusPanel";
            this.flowStatusPanel.Padding = new System.Windows.Forms.Padding(10);
            this.flowStatusPanel.Size = new System.Drawing.Size(1000, 620);
            this.flowStatusPanel.TabIndex = 0;
            // 
            // UC_Assignment_Status
            // 
            this.Controls.Add(this.flowStatusPanel);
            this.Controls.Add(this.panelTop);
            this.Name = "UC_Assignment_Status";
            this.Size = new System.Drawing.Size(1000, 700);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}