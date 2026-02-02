namespace SYU_DBP_DMS_1_1
{
    partial class UC_Assignment_Manage
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer1;

        // 좌측 패널 컨트롤
        private System.Windows.Forms.Label lblStudentList;
        private System.Windows.Forms.DataGridView gridStudents;

        // 우측 패널 레이아웃용
        private System.Windows.Forms.Panel panelRightTop;
        private System.Windows.Forms.Label lblDormitory;
        private System.Windows.Forms.ComboBox cmbDormitory;
        private System.Windows.Forms.Label lblRoomTitle;
        private System.Windows.Forms.FlowLayoutPanel flowRoomPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lblStudentList = new System.Windows.Forms.Label();
            this.gridStudents = new System.Windows.Forms.DataGridView();
            this.flowRoomPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.panelRightTop = new System.Windows.Forms.Panel();
            this.lblDormitory = new System.Windows.Forms.Label();
            this.cmbDormitory = new System.Windows.Forms.ComboBox();
            this.lblRoomTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).BeginInit();
            this.panelRightTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.lblStudentList);
            this.splitContainer1.Panel1.Controls.Add(this.gridStudents);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.flowRoomPanel);
            this.splitContainer1.Panel2.Controls.Add(this.panelRightTop);
            this.splitContainer1.Size = new System.Drawing.Size(1200, 800);
            this.splitContainer1.SplitterDistance = 350;
            this.splitContainer1.TabIndex = 0;
            // 
            // lblStudentList
            // 
            this.lblStudentList.AutoSize = true;
            this.lblStudentList.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblStudentList.Location = new System.Drawing.Point(10, 10);
            this.lblStudentList.Name = "lblStudentList";
            this.lblStudentList.Size = new System.Drawing.Size(146, 28);
            this.lblStudentList.TabIndex = 0;
            this.lblStudentList.Text = "배정 대기 학생";
            // 
            // gridStudents
            // 
            this.gridStudents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStudents.Location = new System.Drawing.Point(10, 40);
            this.gridStudents.Name = "gridStudents";
            this.gridStudents.RowHeadersWidth = 50;
            this.gridStudents.Size = new System.Drawing.Size(330, 750);
            this.gridStudents.TabIndex = 1;
            // 
            // flowRoomPanel
            // 
            this.flowRoomPanel.AutoScroll = true;
            this.flowRoomPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flowRoomPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowRoomPanel.Location = new System.Drawing.Point(0, 80);
            this.flowRoomPanel.Name = "flowRoomPanel";
            this.flowRoomPanel.Padding = new System.Windows.Forms.Padding(10);
            this.flowRoomPanel.Size = new System.Drawing.Size(846, 720);
            this.flowRoomPanel.TabIndex = 1;
            // 
            // panelRightTop
            // 
            this.panelRightTop.Controls.Add(this.lblDormitory);
            this.panelRightTop.Controls.Add(this.cmbDormitory);
            this.panelRightTop.Controls.Add(this.lblRoomTitle);
            this.panelRightTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRightTop.Location = new System.Drawing.Point(0, 0);
            this.panelRightTop.Name = "panelRightTop";
            this.panelRightTop.Size = new System.Drawing.Size(846, 80);
            this.panelRightTop.TabIndex = 0;
            // 
            // lblDormitory
            // 
            this.lblDormitory.AutoSize = true;
            this.lblDormitory.Location = new System.Drawing.Point(15, 15);
            this.lblDormitory.Name = "lblDormitory";
            this.lblDormitory.Size = new System.Drawing.Size(128, 18);
            this.lblDormitory.TabIndex = 0;
            this.lblDormitory.Text = "기숙사동 선택:";
            // 
            // cmbDormitory
            // 
            this.cmbDormitory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDormitory.Location = new System.Drawing.Point(149, 12);
            this.cmbDormitory.Name = "cmbDormitory";
            this.cmbDormitory.Size = new System.Drawing.Size(200, 26);
            this.cmbDormitory.TabIndex = 1;
            this.cmbDormitory.SelectedIndexChanged += new System.EventHandler(this.cmbDormitory_SelectedIndexChanged);
            // 
            // lblRoomTitle
            // 
            this.lblRoomTitle.AutoSize = true;
            this.lblRoomTitle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblRoomTitle.Location = new System.Drawing.Point(15, 45);
            this.lblRoomTitle.Name = "lblRoomTitle";
            this.lblRoomTitle.Size = new System.Drawing.Size(174, 32);
            this.lblRoomTitle.TabIndex = 2;
            this.lblRoomTitle.Text = "호실 배정 현황";
            // 
            // UC_Assignment_Manage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "UC_Assignment_Manage";
            this.Size = new System.Drawing.Size(1200, 800);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).EndInit();
            this.panelRightTop.ResumeLayout(false);
            this.panelRightTop.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}