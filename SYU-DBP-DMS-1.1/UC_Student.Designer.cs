namespace SYU_DBP_DMS_1_1
{
    partial class UC_Student
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitStudent = new System.Windows.Forms.SplitContainer();
            this.gridStudents = new System.Windows.Forms.DataGridView();
            this.grpStudentSearch = new System.Windows.Forms.GroupBox();
            this.btnSearchStudent = new System.Windows.Forms.Button();
            this.txtSearchStudentNumber = new System.Windows.Forms.TextBox();
            this.lblSearchStudentNumber = new System.Windows.Forms.Label();
            this.txtSearchStudentName = new System.Windows.Forms.TextBox();
            this.lblSearchName = new System.Windows.Forms.Label();
            this.grpStudentInfo = new System.Windows.Forms.GroupBox();
            this.gridResidency = new System.Windows.Forms.DataGridView();
            this.cmsResidency = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiAddResidency = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiEditResidency = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDeleteResidency = new System.Windows.Forms.ToolStripMenuItem();
            this.lblResidencyTitle = new System.Windows.Forms.Label();
            this.txtStudentRemark = new System.Windows.Forms.TextBox();
            this.lblStudentRemark = new System.Windows.Forms.Label();
            this.btnDeleteStudent = new System.Windows.Forms.Button();
            this.btnSaveStudent = new System.Windows.Forms.Button();
            this.btnNewStudent = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtStudentNo = new System.Windows.Forms.TextBox();
            this.lblStudentNo = new System.Windows.Forms.Label();
            this.txtStudentId = new System.Windows.Forms.TextBox();
            this.lblStudentId = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitStudent)).BeginInit();
            this.splitStudent.Panel1.SuspendLayout();
            this.splitStudent.Panel2.SuspendLayout();
            this.splitStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).BeginInit();
            this.grpStudentSearch.SuspendLayout();
            this.grpStudentInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResidency)).BeginInit();
            this.cmsResidency.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitStudent
            // 
            this.splitStudent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitStudent.Location = new System.Drawing.Point(0, 0);
            this.splitStudent.Name = "splitStudent";
            this.splitStudent.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitStudent.Panel1
            // 
            this.splitStudent.Panel1.Controls.Add(this.gridStudents);
            this.splitStudent.Panel1.Controls.Add(this.grpStudentSearch);
            // 
            // splitStudent.Panel2
            // 
            this.splitStudent.Panel2.Controls.Add(this.grpStudentInfo);
            this.splitStudent.Size = new System.Drawing.Size(1145, 956);
            this.splitStudent.SplitterDistance = 600;
            this.splitStudent.TabIndex = 0;
            // 
            // gridStudents
            // 
            this.gridStudents.AllowUserToAddRows = false;
            this.gridStudents.AllowUserToDeleteRows = false;
            this.gridStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStudents.Location = new System.Drawing.Point(0, 80);
            this.gridStudents.MultiSelect = false;
            this.gridStudents.Name = "gridStudents";
            this.gridStudents.ReadOnly = true;
            this.gridStudents.RowHeadersWidth = 62;
            this.gridStudents.RowTemplate.Height = 30;
            this.gridStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridStudents.Size = new System.Drawing.Size(1145, 520);
            this.gridStudents.TabIndex = 1;
            this.gridStudents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridStudents_CellClick);
            // 
            // grpStudentSearch
            // 
            this.grpStudentSearch.Controls.Add(this.btnSearchStudent);
            this.grpStudentSearch.Controls.Add(this.txtSearchStudentNumber);
            this.grpStudentSearch.Controls.Add(this.lblSearchStudentNumber);
            this.grpStudentSearch.Controls.Add(this.txtSearchStudentName);
            this.grpStudentSearch.Controls.Add(this.lblSearchName);
            this.grpStudentSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpStudentSearch.Location = new System.Drawing.Point(0, 0);
            this.grpStudentSearch.Name = "grpStudentSearch";
            this.grpStudentSearch.Size = new System.Drawing.Size(1145, 80);
            this.grpStudentSearch.TabIndex = 0;
            this.grpStudentSearch.TabStop = false;
            this.grpStudentSearch.Text = "학생 검색";
            // 
            // btnSearchStudent
            // 
            this.btnSearchStudent.Location = new System.Drawing.Point(550, 25);
            this.btnSearchStudent.Name = "btnSearchStudent";
            this.btnSearchStudent.Size = new System.Drawing.Size(100, 35);
            this.btnSearchStudent.TabIndex = 4;
            this.btnSearchStudent.Text = "검색";
            this.btnSearchStudent.UseVisualStyleBackColor = true;
            this.btnSearchStudent.Click += new System.EventHandler(this.btnSearchStudent_Click);
            // 
            // txtSearchStudentNumber
            // 
            this.txtSearchStudentNumber.Location = new System.Drawing.Point(330, 30);
            this.txtSearchStudentNumber.Name = "txtSearchStudentNumber";
            this.txtSearchStudentNumber.Size = new System.Drawing.Size(150, 28);
            this.txtSearchStudentNumber.TabIndex = 3;
            // 
            // lblSearchStudentNumber
            // 
            this.lblSearchStudentNumber.AutoSize = true;
            this.lblSearchStudentNumber.Location = new System.Drawing.Point(270, 35);
            this.lblSearchStudentNumber.Name = "lblSearchStudentNumber";
            this.lblSearchStudentNumber.Size = new System.Drawing.Size(50, 18);
            this.lblSearchStudentNumber.TabIndex = 2;
            this.lblSearchStudentNumber.Text = "학번:";
            // 
            // txtSearchStudentName
            // 
            this.txtSearchStudentName.Location = new System.Drawing.Point(80, 30);
            this.txtSearchStudentName.Name = "txtSearchStudentName";
            this.txtSearchStudentName.Size = new System.Drawing.Size(150, 28);
            this.txtSearchStudentName.TabIndex = 1;
            // 
            // lblSearchName
            // 
            this.lblSearchName.AutoSize = true;
            this.lblSearchName.Location = new System.Drawing.Point(20, 35);
            this.lblSearchName.Name = "lblSearchName";
            this.lblSearchName.Size = new System.Drawing.Size(50, 18);
            this.lblSearchName.TabIndex = 0;
            this.lblSearchName.Text = "이름:";
            // 
            // grpStudentInfo
            // 
            this.grpStudentInfo.Controls.Add(this.gridResidency);
            this.grpStudentInfo.Controls.Add(this.lblResidencyTitle);
            this.grpStudentInfo.Controls.Add(this.txtStudentRemark);
            this.grpStudentInfo.Controls.Add(this.lblStudentRemark);
            this.grpStudentInfo.Controls.Add(this.btnDeleteStudent);
            this.grpStudentInfo.Controls.Add(this.btnSaveStudent);
            this.grpStudentInfo.Controls.Add(this.btnNewStudent);
            this.grpStudentInfo.Controls.Add(this.cmbStatus);
            this.grpStudentInfo.Controls.Add(this.lblStatus);
            this.grpStudentInfo.Controls.Add(this.txtPhone);
            this.grpStudentInfo.Controls.Add(this.lblPhone);
            this.grpStudentInfo.Controls.Add(this.txtDepartment);
            this.grpStudentInfo.Controls.Add(this.lblDepartment);
            this.grpStudentInfo.Controls.Add(this.cmbGender);
            this.grpStudentInfo.Controls.Add(this.lblGender);
            this.grpStudentInfo.Controls.Add(this.txtName);
            this.grpStudentInfo.Controls.Add(this.lblName);
            this.grpStudentInfo.Controls.Add(this.txtStudentNo);
            this.grpStudentInfo.Controls.Add(this.lblStudentNo);
            this.grpStudentInfo.Controls.Add(this.txtStudentId);
            this.grpStudentInfo.Controls.Add(this.lblStudentId);
            this.grpStudentInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpStudentInfo.Location = new System.Drawing.Point(0, 0);
            this.grpStudentInfo.Name = "grpStudentInfo";
            this.grpStudentInfo.Size = new System.Drawing.Size(1145, 352);
            this.grpStudentInfo.TabIndex = 0;
            this.grpStudentInfo.TabStop = false;
            this.grpStudentInfo.Text = "학생 및 입사 이력 정보";
            // 
            // gridResidency
            // 
            this.gridResidency.AllowUserToAddRows = false;
            this.gridResidency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResidency.ContextMenuStrip = this.cmsResidency;
            this.gridResidency.Location = new System.Drawing.Point(550, 60);
            this.gridResidency.MultiSelect = false;
            this.gridResidency.Name = "gridResidency";
            this.gridResidency.ReadOnly = true;
            this.gridResidency.RowHeadersWidth = 62;
            this.gridResidency.RowTemplate.Height = 30;
            this.gridResidency.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResidency.Size = new System.Drawing.Size(550, 270);
            this.gridResidency.TabIndex = 20;
            // 
            // cmsResidency
            // 
            this.cmsResidency.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsResidency.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiAddResidency,
            this.tsmiEditResidency,
            this.tsmiDeleteResidency});
            this.cmsResidency.Name = "cmsResidency";
            this.cmsResidency.Size = new System.Drawing.Size(202, 100);
            // 
            // tsmiAddResidency
            // 
            this.tsmiAddResidency.Name = "tsmiAddResidency";
            this.tsmiAddResidency.Size = new System.Drawing.Size(201, 32);
            this.tsmiAddResidency.Text = "입사 이력 추가";
            this.tsmiAddResidency.Click += new System.EventHandler(this.tsmiAddResidency_Click);
            // 
            // tsmiEditResidency
            // 
            this.tsmiEditResidency.Name = "tsmiEditResidency";
            this.tsmiEditResidency.Size = new System.Drawing.Size(201, 32);
            this.tsmiEditResidency.Text = "선택 이력 수정";
            this.tsmiEditResidency.Click += new System.EventHandler(this.tsmiEditResidency_Click);
            // 
            // tsmiDeleteResidency
            // 
            this.tsmiDeleteResidency.Name = "tsmiDeleteResidency";
            this.tsmiDeleteResidency.Size = new System.Drawing.Size(201, 32);
            this.tsmiDeleteResidency.Text = "선택 이력 삭제";
            this.tsmiDeleteResidency.Click += new System.EventHandler(this.tsmiDeleteResidency_Click);
            // 
            // lblResidencyTitle
            // 
            this.lblResidencyTitle.AutoSize = true;
            this.lblResidencyTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblResidencyTitle.Location = new System.Drawing.Point(550, 30);
            this.lblResidencyTitle.Name = "lblResidencyTitle";
            this.lblResidencyTitle.Size = new System.Drawing.Size(270, 25);
            this.lblResidencyTitle.TabIndex = 19;
            this.lblResidencyTitle.Text = "입사 이력 (우클릭하여 관리)";
            // 
            // txtStudentRemark
            // 
            this.txtStudentRemark.Location = new System.Drawing.Point(100, 210);
            this.txtStudentRemark.Multiline = true;
            this.txtStudentRemark.Name = "txtStudentRemark";
            this.txtStudentRemark.Size = new System.Drawing.Size(320, 80);
            this.txtStudentRemark.TabIndex = 16;
            // 
            // lblStudentRemark
            // 
            this.lblStudentRemark.AutoSize = true;
            this.lblStudentRemark.Location = new System.Drawing.Point(20, 213);
            this.lblStudentRemark.Name = "lblStudentRemark";
            this.lblStudentRemark.Size = new System.Drawing.Size(50, 18);
            this.lblStudentRemark.TabIndex = 15;
            this.lblStudentRemark.Text = "비고:";
            // 
            // btnDeleteStudent
            // 
            this.btnDeleteStudent.Location = new System.Drawing.Point(320, 300);
            this.btnDeleteStudent.Name = "btnDeleteStudent";
            this.btnDeleteStudent.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteStudent.TabIndex = 19;
            this.btnDeleteStudent.Text = "학생 삭제";
            this.btnDeleteStudent.UseVisualStyleBackColor = true;
            this.btnDeleteStudent.Click += new System.EventHandler(this.btnDeleteStudent_Click);
            // 
            // btnSaveStudent
            // 
            this.btnSaveStudent.Location = new System.Drawing.Point(210, 300);
            this.btnSaveStudent.Name = "btnSaveStudent";
            this.btnSaveStudent.Size = new System.Drawing.Size(100, 35);
            this.btnSaveStudent.TabIndex = 18;
            this.btnSaveStudent.Text = "학생 저장";
            this.btnSaveStudent.UseVisualStyleBackColor = true;
            this.btnSaveStudent.Click += new System.EventHandler(this.btnSaveStudent_Click);
            // 
            // btnNewStudent
            // 
            this.btnNewStudent.Location = new System.Drawing.Point(100, 300);
            this.btnNewStudent.Name = "btnNewStudent";
            this.btnNewStudent.Size = new System.Drawing.Size(100, 35);
            this.btnNewStudent.TabIndex = 17;
            this.btnNewStudent.Text = "신규 입력";
            this.btnNewStudent.UseVisualStyleBackColor = true;
            this.btnNewStudent.Click += new System.EventHandler(this.btnNewStudent_Click);
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "입사",
            "퇴사"});
            this.cmbStatus.Location = new System.Drawing.Point(300, 160);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(120, 26);
            this.cmbStatus.TabIndex = 14;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(240, 165);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(50, 18);
            this.lblStatus.TabIndex = 13;
            this.lblStatus.Text = "상태:";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(100, 160);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(120, 28);
            this.txtPhone.TabIndex = 10;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(20, 165);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(50, 18);
            this.lblPhone.TabIndex = 9;
            this.lblPhone.Text = "전화:";
            // 
            // txtDepartment
            // 
            this.txtDepartment.Location = new System.Drawing.Point(300, 120);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(120, 28);
            this.txtDepartment.TabIndex = 12;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Location = new System.Drawing.Point(240, 125);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(50, 18);
            this.lblDepartment.TabIndex = 11;
            this.lblDepartment.Text = "학과:";
            // 
            // cmbGender
            // 
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Items.AddRange(new object[] {
            "M",
            "F"});
            this.cmbGender.Location = new System.Drawing.Point(100, 120);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(120, 26);
            this.cmbGender.TabIndex = 8;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(20, 125);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(50, 18);
            this.lblGender.TabIndex = 7;
            this.lblGender.Text = "성별:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(300, 80);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(120, 28);
            this.txtName.TabIndex = 6;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(240, 85);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(50, 18);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "이름:";
            // 
            // txtStudentNo
            // 
            this.txtStudentNo.Location = new System.Drawing.Point(100, 80);
            this.txtStudentNo.Name = "txtStudentNo";
            this.txtStudentNo.Size = new System.Drawing.Size(120, 28);
            this.txtStudentNo.TabIndex = 4;
            // 
            // lblStudentNo
            // 
            this.lblStudentNo.AutoSize = true;
            this.lblStudentNo.Location = new System.Drawing.Point(20, 85);
            this.lblStudentNo.Name = "lblStudentNo";
            this.lblStudentNo.Size = new System.Drawing.Size(50, 18);
            this.lblStudentNo.TabIndex = 3;
            this.lblStudentNo.Text = "학번:";
            // 
            // txtStudentId
            // 
            this.txtStudentId.Location = new System.Drawing.Point(100, 40);
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.ReadOnly = true;
            this.txtStudentId.Size = new System.Drawing.Size(120, 28);
            this.txtStudentId.TabIndex = 2;
            // 
            // lblStudentId
            // 
            this.lblStudentId.AutoSize = true;
            this.lblStudentId.Location = new System.Drawing.Point(20, 45);
            this.lblStudentId.Name = "lblStudentId";
            this.lblStudentId.Size = new System.Drawing.Size(30, 18);
            this.lblStudentId.TabIndex = 1;
            this.lblStudentId.Text = "ID:";
            // 
            // UC_Student
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitStudent);
            this.Name = "UC_Student";
            this.Size = new System.Drawing.Size(1145, 956);
            this.splitStudent.Panel1.ResumeLayout(false);
            this.splitStudent.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitStudent)).EndInit();
            this.splitStudent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).EndInit();
            this.grpStudentSearch.ResumeLayout(false);
            this.grpStudentSearch.PerformLayout();
            this.grpStudentInfo.ResumeLayout(false);
            this.grpStudentInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResidency)).EndInit();
            this.cmsResidency.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitStudent;
        private System.Windows.Forms.DataGridView gridStudents;
        private System.Windows.Forms.GroupBox grpStudentSearch;
        private System.Windows.Forms.Button btnSearchStudent;
        private System.Windows.Forms.TextBox txtSearchStudentNumber;
        private System.Windows.Forms.Label lblSearchStudentNumber;
        private System.Windows.Forms.TextBox txtSearchStudentName;
        private System.Windows.Forms.Label lblSearchName;
        private System.Windows.Forms.GroupBox grpStudentInfo;

        // 학생 기본 정보 컨트롤
        private System.Windows.Forms.Button btnDeleteStudent;
        private System.Windows.Forms.Button btnSaveStudent;
        private System.Windows.Forms.Button btnNewStudent;
        private System.Windows.Forms.TextBox txtStudentRemark;
        private System.Windows.Forms.Label lblStudentRemark;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtStudentNo;
        private System.Windows.Forms.Label lblStudentNo;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Label lblStudentId;

        // 입사 이력(Residency) 관리 컨트롤 (New - 우클릭 메뉴 사용)
        private System.Windows.Forms.Label lblResidencyTitle;
        private System.Windows.Forms.DataGridView gridResidency;
        private System.Windows.Forms.ContextMenuStrip cmsResidency;
        private System.Windows.Forms.ToolStripMenuItem tsmiAddResidency;
        private System.Windows.Forms.ToolStripMenuItem tsmiEditResidency;
        private System.Windows.Forms.ToolStripMenuItem tsmiDeleteResidency;
    }
}