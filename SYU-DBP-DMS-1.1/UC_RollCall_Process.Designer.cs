namespace SYU_DBP_DMS_1_1
{
    partial class UC_RollCall_Process
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbDormitory;
        private System.Windows.Forms.Button btnLoadList;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView gridRollCall;

        // 그리드 컬럼 정의
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewComboBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMemo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudentId;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cmbDormitory = new System.Windows.Forms.ComboBox();
            this.btnLoadList = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.gridRollCall = new System.Windows.Forms.DataGridView();
            this.colRoomNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colMemo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStudentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRollCall)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.dtpDate);
            this.panelTop.Controls.Add(this.cmbDormitory);
            this.panelTop.Controls.Add(this.btnLoadList);
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1363, 60);
            this.panelTop.TabIndex = 1;
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(20, 20);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(155, 28);
            this.dtpDate.TabIndex = 0;
            // 
            // cmbDormitory
            // 
            this.cmbDormitory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDormitory.Location = new System.Drawing.Point(202, 20);
            this.cmbDormitory.Name = "cmbDormitory";
            this.cmbDormitory.Size = new System.Drawing.Size(150, 26);
            this.cmbDormitory.TabIndex = 1;
            // 
            // btnLoadList
            // 
            this.btnLoadList.Location = new System.Drawing.Point(362, 18);
            this.btnLoadList.Name = "btnLoadList";
            this.btnLoadList.Size = new System.Drawing.Size(160, 30);
            this.btnLoadList.TabIndex = 2;
            this.btnLoadList.Text = "명단 불러오기";
            this.btnLoadList.Click += new System.EventHandler(this.btnLoadList_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.LightBlue;
            this.btnSave.Location = new System.Drawing.Point(850, 18);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(156, 28);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "점호 결과 저장";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // gridRollCall
            // 
            this.gridRollCall.AllowUserToAddRows = false;
            this.gridRollCall.ColumnHeadersHeight = 34;
            this.gridRollCall.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRoomNo,
            this.colName,
            this.colStatus,
            this.colMemo,
            this.colStudentId});
            this.gridRollCall.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRollCall.Location = new System.Drawing.Point(0, 60);
            this.gridRollCall.Name = "gridRollCall";
            this.gridRollCall.RowHeadersWidth = 62;
            this.gridRollCall.Size = new System.Drawing.Size(1363, 820);
            this.gridRollCall.TabIndex = 0;
            this.gridRollCall.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridRollCall_CellValueChanged);
            this.gridRollCall.CurrentCellDirtyStateChanged += new System.EventHandler(this.gridRollCall_CurrentCellDirtyStateChanged);
            // 
            // colRoomNo
            // 
            this.colRoomNo.HeaderText = "호실";
            this.colRoomNo.MinimumWidth = 8;
            this.colRoomNo.Name = "colRoomNo";
            this.colRoomNo.ReadOnly = true;
            this.colRoomNo.Width = 150;
            // 
            // colName
            // 
            this.colName.HeaderText = "이름";
            this.colName.MinimumWidth = 8;
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 150;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "상태";
            this.colStatus.Items.AddRange(new object[] {
            "출석",
            "외박",
            "면제",
            "미귀가"});
            this.colStatus.MinimumWidth = 8;
            this.colStatus.Name = "colStatus";
            this.colStatus.Width = 150;
            // 
            // colMemo
            // 
            this.colMemo.HeaderText = "비고";
            this.colMemo.MinimumWidth = 8;
            this.colMemo.Name = "colMemo";
            this.colMemo.Width = 300;
            // 
            // colStudentId
            // 
            this.colStudentId.MinimumWidth = 8;
            this.colStudentId.Name = "colStudentId";
            this.colStudentId.Visible = false;
            this.colStudentId.Width = 150;
            // 
            // UC_RollCall_Process
            // 
            this.Controls.Add(this.gridRollCall);
            this.Controls.Add(this.panelTop);
            this.Name = "UC_RollCall_Process";
            this.Size = new System.Drawing.Size(1363, 880);
            this.panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRollCall)).EndInit();
            this.ResumeLayout(false);

        }
    }
}