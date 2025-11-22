namespace SYU_DBP_DMS_1_1
{
    partial class UC_Assignment_Manage
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label lblStudentList;
        private System.Windows.Forms.DataGridView gridStudents;
        private System.Windows.Forms.Label lblDormitory;
        private System.Windows.Forms.ComboBox cmbDormitory;
        private System.Windows.Forms.FlowLayoutPanel flowRoomPanel;
        private System.Windows.Forms.Label lblRoomTitle;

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
            this.lblDormitory = new System.Windows.Forms.Label();
            this.cmbDormitory = new System.Windows.Forms.ComboBox();
            this.flowRoomPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRoomTitle = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).BeginInit();
            this.SuspendLayout();

            // splitContainer1
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Size = new System.Drawing.Size(1000, 700);
            this.splitContainer1.SplitterDistance = 300;

            // --- Panel 1 (Left) ---
            this.lblStudentList.AutoSize = true;
            this.lblStudentList.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblStudentList.Location = new System.Drawing.Point(10, 10);
            this.lblStudentList.Text = "배정 대기 학생 (다중 선택)";

            this.gridStudents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.gridStudents.Location = new System.Drawing.Point(10, 40);
            this.gridStudents.Size = new System.Drawing.Size(280, 650);

            this.splitContainer1.Panel1.Controls.Add(this.lblStudentList);
            this.splitContainer1.Panel1.Controls.Add(this.gridStudents);

            // --- Panel 2 (Right) ---
            this.lblDormitory.AutoSize = true;
            this.lblDormitory.Location = new System.Drawing.Point(15, 15);
            this.lblDormitory.Text = "기숙사동 선택:";

            this.cmbDormitory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDormitory.Location = new System.Drawing.Point(130, 12);
            this.cmbDormitory.Width = 200;
            this.cmbDormitory.SelectedIndexChanged += new System.EventHandler(this.cmbDormitory_SelectedIndexChanged);

            this.lblRoomTitle.AutoSize = true;
            this.lblRoomTitle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblRoomTitle.Location = new System.Drawing.Point(15, 50);
            this.lblRoomTitle.Text = "호실 배정 현황 (빈 자리를 클릭하여 배정하세요)";

            this.flowRoomPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowRoomPanel.AutoScroll = true;
            this.flowRoomPanel.BackColor = System.Drawing.Color.WhiteSmoke; // 배경색 구분
            this.flowRoomPanel.Location = new System.Drawing.Point(15, 80);
            this.flowRoomPanel.Size = new System.Drawing.Size(670, 600);

            this.splitContainer1.Panel2.Controls.Add(this.lblDormitory);
            this.splitContainer1.Panel2.Controls.Add(this.cmbDormitory);
            this.splitContainer1.Panel2.Controls.Add(this.lblRoomTitle);
            this.splitContainer1.Panel2.Controls.Add(this.flowRoomPanel);

            this.Controls.Add(this.splitContainer1);

            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).EndInit();
            this.ResumeLayout(false);
        }
    }
}