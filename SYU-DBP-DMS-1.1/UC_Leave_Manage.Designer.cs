namespace SYU_DBP_DMS_1_1
{
    partial class UC_Leave_Manage
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer1;

        // 좌측
        private System.Windows.Forms.Panel panelLeftTop;
        private System.Windows.Forms.Label lblDormitory;
        private System.Windows.Forms.ComboBox cmbDormitory;
        private System.Windows.Forms.Label lblStudentTitle;
        private System.Windows.Forms.DataGridView gridStudents;

        // 우측
        private System.Windows.Forms.Label lblSelectedStudent;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpTargetDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView gridLeaveHistory;

        // Grid Columns
        private System.Windows.Forms.DataGridViewTextBoxColumn colLeaveID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTargetDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReason;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.gridStudents = new System.Windows.Forms.DataGridView();
            this.panelLeftTop = new System.Windows.Forms.Panel();
            this.lblDormitory = new System.Windows.Forms.Label();
            this.cmbDormitory = new System.Windows.Forms.ComboBox();
            this.lblStudentTitle = new System.Windows.Forms.Label();
            this.gridLeaveHistory = new System.Windows.Forms.DataGridView();
            this.colLeaveID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTargetDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelInput = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpTargetDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblSelectedStudent = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).BeginInit();
            this.panelLeftTop.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.panelLeftTop);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gridLeaveHistory);
            this.splitContainer1.Panel2.Controls.Add(this.panelInput);
            this.splitContainer1.Panel2.Controls.Add(this.lblSelectedStudent);
            this.splitContainer1.Size = new System.Drawing.Size(1328, 895);
            this.splitContainer1.SplitterDistance = 442;
            this.splitContainer1.TabIndex = 0;
            // 
            // gridStudents
            // 
            this.gridStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStudents.Location = new System.Drawing.Point(0, 80);
            this.gridStudents.MultiSelect = false;
            this.gridStudents.Name = "gridStudents";
            this.gridStudents.RowHeadersWidth = 62;
            this.gridStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridStudents.Size = new System.Drawing.Size(442, 815);
            this.gridStudents.TabIndex = 0;
            this.gridStudents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridStudents_CellClick);
            // 
            // panelLeftTop
            // 
            this.panelLeftTop.Controls.Add(this.lblDormitory);
            this.panelLeftTop.Controls.Add(this.cmbDormitory);
            this.panelLeftTop.Controls.Add(this.lblStudentTitle);
            this.panelLeftTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLeftTop.Location = new System.Drawing.Point(0, 0);
            this.panelLeftTop.Name = "panelLeftTop";
            this.panelLeftTop.Size = new System.Drawing.Size(442, 80);
            this.panelLeftTop.TabIndex = 1;
            // 
            // lblDormitory
            // 
            this.lblDormitory.AutoSize = true;
            this.lblDormitory.Location = new System.Drawing.Point(12, 15);
            this.lblDormitory.Name = "lblDormitory";
            this.lblDormitory.Size = new System.Drawing.Size(86, 18);
            this.lblDormitory.TabIndex = 0;
            this.lblDormitory.Text = "기숙사동:";
            // 
            // cmbDormitory
            // 
            this.cmbDormitory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDormitory.Location = new System.Drawing.Point(104, 12);
            this.cmbDormitory.Name = "cmbDormitory";
            this.cmbDormitory.Size = new System.Drawing.Size(150, 26);
            this.cmbDormitory.TabIndex = 1;
            this.cmbDormitory.SelectedIndexChanged += new System.EventHandler(this.cmbDormitory_SelectedIndexChanged);
            // 
            // lblStudentTitle
            // 
            this.lblStudentTitle.AutoSize = true;
            this.lblStudentTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblStudentTitle.Location = new System.Drawing.Point(12, 50);
            this.lblStudentTitle.Name = "lblStudentTitle";
            this.lblStudentTitle.Size = new System.Drawing.Size(228, 25);
            this.lblStudentTitle.TabIndex = 2;
            this.lblStudentTitle.Text = "학생 목록 (해당 동 거주자)";
            // 
            // gridLeaveHistory
            // 
            this.gridLeaveHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridLeaveHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLeaveID,
            this.colTargetDate,
            this.colType,
            this.colReason});
            this.gridLeaveHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLeaveHistory.Location = new System.Drawing.Point(0, 220);
            this.gridLeaveHistory.Name = "gridLeaveHistory";
            this.gridLeaveHistory.RowHeadersWidth = 62;
            this.gridLeaveHistory.Size = new System.Drawing.Size(882, 675);
            this.gridLeaveHistory.TabIndex = 0;
            // 
            // colLeaveID
            // 
            this.colLeaveID.MinimumWidth = 8;
            this.colLeaveID.Name = "colLeaveID";
            this.colLeaveID.Visible = false;
            this.colLeaveID.Width = 150;
            // 
            // colTargetDate
            // 
            this.colTargetDate.HeaderText = "날짜";
            this.colTargetDate.MinimumWidth = 8;
            this.colTargetDate.Name = "colTargetDate";
            this.colTargetDate.Width = 150;
            // 
            // colType
            // 
            this.colType.HeaderText = "구분";
            this.colType.MinimumWidth = 8;
            this.colType.Name = "colType";
            this.colType.Width = 150;
            // 
            // colReason
            // 
            this.colReason.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colReason.HeaderText = "사유";
            this.colReason.MinimumWidth = 8;
            this.colReason.Name = "colReason";
            // 
            // panelInput
            // 
            this.panelInput.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelInput.Controls.Add(this.lblDate);
            this.panelInput.Controls.Add(this.dtpTargetDate);
            this.panelInput.Controls.Add(this.label1);
            this.panelInput.Controls.Add(this.cmbType);
            this.panelInput.Controls.Add(this.label2);
            this.panelInput.Controls.Add(this.txtReason);
            this.panelInput.Controls.Add(this.btnAdd);
            this.panelInput.Controls.Add(this.btnDelete);
            this.panelInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInput.Location = new System.Drawing.Point(0, 40);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(882, 180);
            this.panelInput.TabIndex = 1;
            // 
            // lblDate
            // 
            this.lblDate.Location = new System.Drawing.Point(20, 17);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(100, 23);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "날짜";
            // 
            // dtpTargetDate
            // 
            this.dtpTargetDate.Location = new System.Drawing.Point(131, 10);
            this.dtpTargetDate.Name = "dtpTargetDate";
            this.dtpTargetDate.Size = new System.Drawing.Size(259, 28);
            this.dtpTargetDate.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "구분";
            // 
            // cmbType
            // 
            this.cmbType.Items.AddRange(new object[] {
            "외박",
            "면제"});
            this.cmbType.Location = new System.Drawing.Point(131, 50);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(121, 26);
            this.cmbType.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "사유";
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(131, 90);
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(300, 28);
            this.txtReason.TabIndex = 5;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(451, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 66);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "추가";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(451, 90);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "선택 삭제";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblSelectedStudent
            // 
            this.lblSelectedStudent.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelectedStudent.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblSelectedStudent.Location = new System.Drawing.Point(0, 0);
            this.lblSelectedStudent.Name = "lblSelectedStudent";
            this.lblSelectedStudent.Size = new System.Drawing.Size(882, 40);
            this.lblSelectedStudent.TabIndex = 2;
            this.lblSelectedStudent.Text = "선택된 학생: 없음";
            this.lblSelectedStudent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // UC_Leave_Manage
            // 
            this.Controls.Add(this.splitContainer1);
            this.Name = "UC_Leave_Manage";
            this.Size = new System.Drawing.Size(1328, 895);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).EndInit();
            this.panelLeftTop.ResumeLayout(false);
            this.panelLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLeaveHistory)).EndInit();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}