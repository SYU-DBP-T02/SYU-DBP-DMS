// 네임스페이스가 새 프로젝트 이름으로 변경되었습니다.
namespace SYU_DBP_DMS_1_1
{
    partial class UC_Student
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.splitStudent = new System.Windows.Forms.SplitContainer();
            this.gridStudents = new System.Windows.Forms.DataGridView();
            this.grpStudentSearch = new System.Windows.Forms.GroupBox();
            this.btnSearchStudent = new System.Windows.Forms.Button();
            this.txtSearchStudentNumber = new System.Windows.Forms.TextBox();
            this.lblSearchStudentNumber = new System.Windows.Forms.Label();
            this.txtSearchStudentName = new System.Windows.Forms.TextBox();
            this.lblSearchName = new System.Windows.Forms.Label();
            this.splitStudentDetail = new System.Windows.Forms.SplitContainer();
            this.grpStudentInfo = new System.Windows.Forms.GroupBox();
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
            this.grpResidency = new System.Windows.Forms.GroupBox();
            this.gridResidency = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.splitStudent)).BeginInit();
            this.splitStudent.Panel1.SuspendLayout();
            this.splitStudent.Panel2.SuspendLayout();
            this.splitStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).BeginInit();
            this.grpStudentSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitStudentDetail)).BeginInit();
            this.splitStudentDetail.Panel1.SuspendLayout();
            this.splitStudentDetail.Panel2.SuspendLayout();
            this.splitStudentDetail.SuspendLayout();
            this.grpStudentInfo.SuspendLayout();
            this.grpResidency.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResidency)).BeginInit();
            this.SuspendLayout();
            // 
            // splitStudent
            // 
            this.splitStudent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitStudent.Location = new System.Drawing.Point(0, 0);
            this.splitStudent.Name = "splitStudent";
            // 
            // splitStudent.Panel1
            // 
            this.splitStudent.Panel1.Controls.Add(this.gridStudents);
            this.splitStudent.Panel1.Controls.Add(this.grpStudentSearch);
            // 
            // splitStudent.Panel2
            // 
            this.splitStudent.Panel2.Controls.Add(this.splitStudentDetail);
            this.splitStudent.Size = new System.Drawing.Size(1145, 956);
            this.splitStudent.SplitterDistance = 381;
            this.splitStudent.TabIndex = 1;
            // 
            // gridStudents
            // 
            this.gridStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStudents.Location = new System.Drawing.Point(0, 137);
            this.gridStudents.Name = "gridStudents";
            this.gridStudents.RowHeadersWidth = 62;
            this.gridStudents.RowTemplate.Height = 30;
            this.gridStudents.Size = new System.Drawing.Size(381, 819);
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
            this.grpStudentSearch.Size = new System.Drawing.Size(381, 137);
            this.grpStudentSearch.TabIndex = 0;
            this.grpStudentSearch.TabStop = false;
            this.grpStudentSearch.Text = "학생 검색";
            // 
            // btnSearchStudent
            // 
            this.btnSearchStudent.Location = new System.Drawing.Point(279, 55);
            this.btnSearchStudent.Name = "btnSearchStudent";
            this.btnSearchStudent.Size = new System.Drawing.Size(89, 49);
            this.btnSearchStudent.TabIndex = 4;
            this.btnSearchStudent.Text = "검색";
            this.btnSearchStudent.UseVisualStyleBackColor = true;
            this.btnSearchStudent.Click += new System.EventHandler(this.btnSearchStudent_Click);
            // 
            // txtSearchStudentNumber
            // 
            this.txtSearchStudentNumber.Location = new System.Drawing.Point(62, 76);
            this.txtSearchStudentNumber.Name = "txtSearchStudentNumber";
            this.txtSearchStudentNumber.Size = new System.Drawing.Size(202, 28);
            this.txtSearchStudentNumber.TabIndex = 3;
            // 
            // lblSearchStudentNumber
            // 
            this.lblSearchStudentNumber.AutoSize = true;
            this.lblSearchStudentNumber.Location = new System.Drawing.Point(6, 79);
            this.lblSearchStudentNumber.Name = "lblSearchStudentNumber";
            this.lblSearchStudentNumber.Size = new System.Drawing.Size(50, 18);
            this.lblSearchStudentNumber.TabIndex = 2;
            this.lblSearchStudentNumber.Text = "학번:";
            // 
            // txtSearchStudentName
            // 
            this.txtSearchStudentName.Location = new System.Drawing.Point(62, 36);
            this.txtSearchStudentName.Name = "txtSearchStudentName";
            this.txtSearchStudentName.Size = new System.Drawing.Size(202, 28);
            this.txtSearchStudentName.TabIndex = 1;
            // 
            // lblSearchName
            // 
            this.lblSearchName.AutoSize = true;
            this.lblSearchName.Location = new System.Drawing.Point(6, 39);
            this.lblSearchName.Name = "lblSearchName";
            this.lblSearchName.Size = new System.Drawing.Size(50, 18);
            this.lblSearchName.TabIndex = 0;
            this.lblSearchName.Text = "이름:";
            // 
            // splitStudentDetail
            // 
            this.splitStudentDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitStudentDetail.Location = new System.Drawing.Point(0, 0);
            this.splitStudentDetail.Name = "splitStudentDetail";
            this.splitStudentDetail.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitStudentDetail.Panel1
            // 
            this.splitStudentDetail.Panel1.Controls.Add(this.grpStudentInfo);
            // 
            // splitStudentDetail.Panel2
            // 
            this.splitStudentDetail.Panel2.Controls.Add(this.grpResidency);
            this.splitStudentDetail.Size = new System.Drawing.Size(760, 956);
            this.splitStudentDetail.SplitterDistance = 472;
            this.splitStudentDetail.TabIndex = 0;
            // 
            // grpStudentInfo
            // 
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
            this.grpStudentInfo.Size = new System.Drawing.Size(760, 472);
            this.grpStudentInfo.TabIndex = 3;
            this.grpStudentInfo.TabStop = false;
            this.grpStudentInfo.Text = "학생 기본 정보";
            // 
            // txtStudentRemark
            // 
            this.txtStudentRemark.Location = new System.Drawing.Point(122, 346);
            this.txtStudentRemark.Multiline = true;
            this.txtStudentRemark.Name = "txtStudentRemark";
            this.txtStudentRemark.Size = new System.Drawing.Size(401, 80);
            this.txtStudentRemark.TabIndex = 16;
            // 
            // lblStudentRemark
            // 
            this.lblStudentRemark.AutoSize = true;
            this.lblStudentRemark.Location = new System.Drawing.Point(21, 346);
            this.lblStudentRemark.Name = "lblStudentRemark";
            this.lblStudentRemark.Size = new System.Drawing.Size(86, 18);
            this.lblStudentRemark.TabIndex = 15;
            this.lblStudentRemark.Text = "특이사항:";
            // 
            // btnDeleteStudent
            // 
            this.btnDeleteStudent.Location = new System.Drawing.Point(593, 405);
            this.btnDeleteStudent.Name = "btnDeleteStudent";
            this.btnDeleteStudent.Size = new System.Drawing.Size(120, 40);
            this.btnDeleteStudent.TabIndex = 19;
            this.btnDeleteStudent.Text = "학생 삭제";
            this.btnDeleteStudent.UseVisualStyleBackColor = true;
            this.btnDeleteStudent.Click += new System.EventHandler(this.btnDeleteStudent_Click);
            // 
            // btnSaveStudent
            // 
            this.btnSaveStudent.Location = new System.Drawing.Point(593, 346);
            this.btnSaveStudent.Name = "btnSaveStudent";
            this.btnSaveStudent.Size = new System.Drawing.Size(120, 40);
            this.btnSaveStudent.TabIndex = 18;
            this.btnSaveStudent.Text = "정보 저장";
            this.btnSaveStudent.UseVisualStyleBackColor = true;
            this.btnSaveStudent.Click += new System.EventHandler(this.btnSaveStudent_Click);
            // 
            // btnNewStudent
            // 
            this.btnNewStudent.Location = new System.Drawing.Point(593, 290);
            this.btnNewStudent.Name = "btnNewStudent";
            this.btnNewStudent.Size = new System.Drawing.Size(120, 40);
            this.btnNewStudent.TabIndex = 17;
            this.btnNewStudent.Text = "신규 등록";
            this.btnNewStudent.UseVisualStyleBackColor = true;
            this.btnNewStudent.Click += new System.EventHandler(this.btnNewStudent_Click);
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "입사",
            "퇴사"});
            this.cmbStatus.Location = new System.Drawing.Point(123, 298);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(154, 26);
            this.cmbStatus.TabIndex = 14;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(21, 301);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(50, 18);
            this.lblStatus.TabIndex = 13;
            this.lblStatus.Text = "상태:";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(122, 204);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(400, 28);
            this.txtPhone.TabIndex = 10;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(20, 207);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(86, 18);
            this.lblPhone.TabIndex = 9;
            this.lblPhone.Text = "전화번호:";
            // 
            // txtDepartment
            // 
            this.txtDepartment.Location = new System.Drawing.Point(122, 250);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(400, 28);
            this.txtDepartment.TabIndex = 12;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Location = new System.Drawing.Point(20, 253);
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
            this.cmbGender.Location = new System.Drawing.Point(122, 160);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(154, 26);
            this.cmbGender.TabIndex = 8;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(20, 163);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(50, 18);
            this.lblGender.TabIndex = 7;
            this.lblGender.Text = "성별:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(122, 116);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(400, 28);
            this.txtName.TabIndex = 6;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 119);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(50, 18);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "이름:";
            // 
            // txtStudentNo
            // 
            this.txtStudentNo.Location = new System.Drawing.Point(123, 76);
            this.txtStudentNo.Name = "txtStudentNo";
            this.txtStudentNo.Size = new System.Drawing.Size(400, 28);
            this.txtStudentNo.TabIndex = 4;
            // 
            // lblStudentNo
            // 
            this.lblStudentNo.AutoSize = true;
            this.lblStudentNo.Location = new System.Drawing.Point(19, 79);
            this.lblStudentNo.Name = "lblStudentNo";
            this.lblStudentNo.Size = new System.Drawing.Size(50, 18);
            this.lblStudentNo.TabIndex = 3;
            this.lblStudentNo.Text = "학번:";
            // 
            // txtStudentId
            // 
            this.txtStudentId.Location = new System.Drawing.Point(122, 36);
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.ReadOnly = true;
            this.txtStudentId.Size = new System.Drawing.Size(400, 28);
            this.txtStudentId.TabIndex = 2;
            // 
            // lblStudentId
            // 
            this.lblStudentId.AutoSize = true;
            this.lblStudentId.Location = new System.Drawing.Point(18, 39);
            this.lblStudentId.Name = "lblStudentId";
            this.lblStudentId.Size = new System.Drawing.Size(70, 18);
            this.lblStudentId.TabIndex = 1;
            this.lblStudentId.Text = "학생 ID:";
            // 
            // grpResidency
            // 
            this.grpResidency.Controls.Add(this.gridResidency);
            this.grpResidency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpResidency.Location = new System.Drawing.Point(0, 0);
            this.grpResidency.Name = "grpResidency";
            this.grpResidency.Size = new System.Drawing.Size(760, 480);
            this.grpResidency.TabIndex = 0;
            this.grpResidency.TabStop = false;
            this.grpResidency.Text = "입사 이력 (StudentTermResidency)";
            // 
            // gridResidency
            // 
            this.gridResidency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResidency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridResidency.Location = new System.Drawing.Point(3, 24);
            this.gridResidency.Name = "gridResidency";
            this.gridResidency.RowHeadersWidth = 62;
            this.gridResidency.RowTemplate.Height = 30;
            this.gridResidency.Size = new System.Drawing.Size(754, 453);
            this.gridResidency.TabIndex = 0;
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
            this.splitStudentDetail.Panel1.ResumeLayout(false);
            this.splitStudentDetail.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitStudentDetail)).EndInit();
            this.splitStudentDetail.ResumeLayout(false);
            this.grpStudentInfo.ResumeLayout(false);
            this.grpStudentInfo.PerformLayout();
            this.grpResidency.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridResidency)).EndInit();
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
        private System.Windows.Forms.SplitContainer splitStudentDetail;
        private System.Windows.Forms.GroupBox grpStudentInfo;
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
        private System.Windows.Forms.GroupBox grpResidency;
        private System.Windows.Forms.DataGridView gridResidency;
    }
}