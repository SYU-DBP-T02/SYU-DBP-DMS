namespace SYU_DBP_DMS_1_1
{
    partial class UC_Leave_Manage
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView gridStudents;
        private System.Windows.Forms.Label lblLeftTitle;
        private System.Windows.Forms.DataGridView gridLeaveHistory;
        private System.Windows.Forms.Label lblSelectedStudent;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.DateTimePicker dtpTargetDate;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblDate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.gridStudents = new System.Windows.Forms.DataGridView();
            this.lblLeftTitle = new System.Windows.Forms.Label();
            this.gridLeaveHistory = new System.Windows.Forms.DataGridView();
            this.panelInput = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpTargetDate = new System.Windows.Forms.DateTimePicker();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblSelectedStudent = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLeaveHistory)).BeginInit();
            this.panelInput.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.gridStudents);
            this.splitContainer1.Panel1.Controls.Add(this.lblLeftTitle);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gridLeaveHistory);
            this.splitContainer1.Panel2.Controls.Add(this.panelInput);
            this.splitContainer1.Panel2.Controls.Add(this.lblSelectedStudent);
            this.splitContainer1.Size = new System.Drawing.Size(1373, 889);
            this.splitContainer1.SplitterDistance = 683;
            this.splitContainer1.TabIndex = 0;
            // 
            // gridStudents
            // 
            this.gridStudents.ColumnHeadersHeight = 34;
            this.gridStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStudents.Location = new System.Drawing.Point(0, 30);
            this.gridStudents.Name = "gridStudents";
            this.gridStudents.RowHeadersWidth = 62;
            this.gridStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridStudents.Size = new System.Drawing.Size(683, 859);
            this.gridStudents.TabIndex = 0;
            this.gridStudents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridStudents_CellClick);
            // 
            // lblLeftTitle
            // 
            this.lblLeftTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLeftTitle.Location = new System.Drawing.Point(0, 0);
            this.lblLeftTitle.Name = "lblLeftTitle";
            this.lblLeftTitle.Size = new System.Drawing.Size(683, 30);
            this.lblLeftTitle.TabIndex = 1;
            this.lblLeftTitle.Text = "1. 학생 선택";
            // 
            // gridLeaveHistory
            // 
            this.gridLeaveHistory.ColumnHeadersHeight = 34;
            this.gridLeaveHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLeaveHistory.Location = new System.Drawing.Point(0, 130);
            this.gridLeaveHistory.Name = "gridLeaveHistory";
            this.gridLeaveHistory.RowHeadersWidth = 62;
            this.gridLeaveHistory.Size = new System.Drawing.Size(686, 759);
            this.gridLeaveHistory.TabIndex = 0;
            // 
            // panelInput
            // 
            this.panelInput.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelInput.Controls.Add(this.lblDate);
            this.panelInput.Controls.Add(this.dtpTargetDate);
            this.panelInput.Controls.Add(this.cmbType);
            this.panelInput.Controls.Add(this.txtReason);
            this.panelInput.Controls.Add(this.btnAdd);
            this.panelInput.Controls.Add(this.btnDelete);
            this.panelInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInput.Location = new System.Drawing.Point(0, 30);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(686, 100);
            this.panelInput.TabIndex = 1;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(10, 15);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(156, 18);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "날짜 / 구분 / 사유";
            // 
            // dtpTargetDate
            // 
            this.dtpTargetDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTargetDate.Location = new System.Drawing.Point(10, 40);
            this.dtpTargetDate.Name = "dtpTargetDate";
            this.dtpTargetDate.Size = new System.Drawing.Size(156, 28);
            this.dtpTargetDate.TabIndex = 1;
            // 
            // cmbType
            // 
            this.cmbType.Items.AddRange(new object[] {
            "외박",
            "면제"});
            this.cmbType.Location = new System.Drawing.Point(183, 40);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(80, 26);
            this.cmbType.TabIndex = 2;
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(273, 40);
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(200, 28);
            this.txtReason.TabIndex = 3;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(483, 38);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 30);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "추가";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(573, 38);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 28);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "선택 삭제";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblSelectedStudent
            // 
            this.lblSelectedStudent.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelectedStudent.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelectedStudent.Location = new System.Drawing.Point(0, 0);
            this.lblSelectedStudent.Name = "lblSelectedStudent";
            this.lblSelectedStudent.Size = new System.Drawing.Size(686, 30);
            this.lblSelectedStudent.TabIndex = 2;
            this.lblSelectedStudent.Text = "선택된 학생: 없음";
            // 
            // UC_Leave_Manage
            // 
            this.Controls.Add(this.splitContainer1);
            this.Name = "UC_Leave_Manage";
            this.Size = new System.Drawing.Size(1373, 889);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLeaveHistory)).EndInit();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}