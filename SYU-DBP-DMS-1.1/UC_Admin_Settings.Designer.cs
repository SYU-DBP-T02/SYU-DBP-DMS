namespace SYU_DBP_DMS_1_1
{
    partial class UC_Admin_Settings
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // 탭 컨트롤 및 탭 페이지
        private System.Windows.Forms.TabControl tabAdminSettings;
        private System.Windows.Forms.TabPage tabPageTerm;
        private System.Windows.Forms.TabPage tabPageDormitory;
        private System.Windows.Forms.TabPage tabPageRoomMaster;

        // [Tab 1: 학기 관리] - 수정됨
        private System.Windows.Forms.DataGridView gridTerms;
        private System.Windows.Forms.Button btnTermNew;   // 신규 등록 버튼
        private System.Windows.Forms.Button btnTermEdit;  // 수정 버튼

        // [Tab 2: 기숙사동 관리]
        private System.Windows.Forms.DataGridView gridDormitories;
        private System.Windows.Forms.Button btnSaveDorm;
        private System.Windows.Forms.Button btnDelDorm;

        // [Tab 3: 호실 관리]
        private System.Windows.Forms.DataGridView gridRooms;
        private System.Windows.Forms.Button btnSaveRoom;
        private System.Windows.Forms.Button btnDelRoom;
        private System.Windows.Forms.ComboBox cmbSelectDormForRoom;
        private System.Windows.Forms.Label lblFilterDorm;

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
            this.tabAdminSettings = new System.Windows.Forms.TabControl();
            this.tabPageTerm = new System.Windows.Forms.TabPage();
            this.gridTerms = new System.Windows.Forms.DataGridView();
            this.btnTermNew = new System.Windows.Forms.Button();
            this.btnTermEdit = new System.Windows.Forms.Button();
            this.tabPageDormitory = new System.Windows.Forms.TabPage();
            this.gridDormitories = new System.Windows.Forms.DataGridView();
            this.btnSaveDorm = new System.Windows.Forms.Button();
            this.btnDelDorm = new System.Windows.Forms.Button();
            this.tabPageRoomMaster = new System.Windows.Forms.TabPage();
            this.lblFilterDorm = new System.Windows.Forms.Label();
            this.cmbSelectDormForRoom = new System.Windows.Forms.ComboBox();
            this.gridRooms = new System.Windows.Forms.DataGridView();
            this.btnSaveRoom = new System.Windows.Forms.Button();
            this.btnDelRoom = new System.Windows.Forms.Button();
            this.tabAdminSettings.SuspendLayout();
            this.tabPageTerm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTerms)).BeginInit();
            this.tabPageDormitory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDormitories)).BeginInit();
            this.tabPageRoomMaster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).BeginInit();
            this.SuspendLayout();
            // 
            // tabAdminSettings
            // 
            this.tabAdminSettings.Controls.Add(this.tabPageTerm);
            this.tabAdminSettings.Controls.Add(this.tabPageDormitory);
            this.tabAdminSettings.Controls.Add(this.tabPageRoomMaster);
            this.tabAdminSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabAdminSettings.ItemSize = new System.Drawing.Size(100, 30);
            this.tabAdminSettings.Location = new System.Drawing.Point(0, 0);
            this.tabAdminSettings.Name = "tabAdminSettings";
            this.tabAdminSettings.SelectedIndex = 0;
            this.tabAdminSettings.Size = new System.Drawing.Size(1000, 700);
            this.tabAdminSettings.TabIndex = 0;
            // 
            // tabPageTerm
            // 
            this.tabPageTerm.Controls.Add(this.gridTerms);
            this.tabPageTerm.Controls.Add(this.btnTermNew);
            this.tabPageTerm.Controls.Add(this.btnTermEdit);
            this.tabPageTerm.Location = new System.Drawing.Point(4, 34);
            this.tabPageTerm.Name = "tabPageTerm";
            this.tabPageTerm.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageTerm.Size = new System.Drawing.Size(992, 662);
            this.tabPageTerm.TabIndex = 0;
            this.tabPageTerm.Text = "학기(Term) 관리";
            this.tabPageTerm.UseVisualStyleBackColor = true;
            // 
            // gridTerms
            // 
            this.gridTerms.AllowUserToAddRows = false;
            this.gridTerms.AllowUserToDeleteRows = false;
            this.gridTerms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTerms.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridTerms.Location = new System.Drawing.Point(10, 10);
            this.gridTerms.MultiSelect = false;
            this.gridTerms.Name = "gridTerms";
            this.gridTerms.ReadOnly = true;
            this.gridTerms.RowHeadersWidth = 62;
            this.gridTerms.RowTemplate.Height = 30;
            this.gridTerms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTerms.Size = new System.Drawing.Size(972, 550);
            this.gridTerms.TabIndex = 0;
            // 
            // btnTermNew
            // 
            this.btnTermNew.BackColor = System.Drawing.Color.AliceBlue;
            this.btnTermNew.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnTermNew.Location = new System.Drawing.Point(20, 580);
            this.btnTermNew.Name = "btnTermNew";
            this.btnTermNew.Size = new System.Drawing.Size(180, 50);
            this.btnTermNew.TabIndex = 1;
            this.btnTermNew.Text = "신규 학기 등록";
            this.btnTermNew.UseVisualStyleBackColor = false;
            this.btnTermNew.Click += new System.EventHandler(this.btnTermNew_Click);
            // 
            // btnTermEdit
            // 
            this.btnTermEdit.Location = new System.Drawing.Point(220, 580);
            this.btnTermEdit.Name = "btnTermEdit";
            this.btnTermEdit.Size = new System.Drawing.Size(180, 50);
            this.btnTermEdit.TabIndex = 2;
            this.btnTermEdit.Text = "선택 학기 기간 수정";
            this.btnTermEdit.UseVisualStyleBackColor = true;
            this.btnTermEdit.Click += new System.EventHandler(this.btnTermEdit_Click);
            // 
            // tabPageDormitory
            // 
            this.tabPageDormitory.Controls.Add(this.gridDormitories);
            this.tabPageDormitory.Controls.Add(this.btnSaveDorm);
            this.tabPageDormitory.Controls.Add(this.btnDelDorm);
            this.tabPageDormitory.Location = new System.Drawing.Point(4, 34);
            this.tabPageDormitory.Name = "tabPageDormitory";
            this.tabPageDormitory.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDormitory.Size = new System.Drawing.Size(992, 662);
            this.tabPageDormitory.TabIndex = 1;
            this.tabPageDormitory.Text = "기숙사동(Dormitory) 관리";
            this.tabPageDormitory.UseVisualStyleBackColor = true;
            // 
            // gridDormitories
            // 
            this.gridDormitories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDormitories.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridDormitories.Location = new System.Drawing.Point(3, 3);
            this.gridDormitories.Name = "gridDormitories";
            this.gridDormitories.RowHeadersWidth = 62;
            this.gridDormitories.RowTemplate.Height = 30;
            this.gridDormitories.Size = new System.Drawing.Size(986, 550);
            this.gridDormitories.TabIndex = 0;
            // 
            // btnSaveDorm
            // 
            this.btnSaveDorm.Location = new System.Drawing.Point(20, 580);
            this.btnSaveDorm.Name = "btnSaveDorm";
            this.btnSaveDorm.Size = new System.Drawing.Size(120, 40);
            this.btnSaveDorm.TabIndex = 1;
            this.btnSaveDorm.Text = "저장";
            this.btnSaveDorm.UseVisualStyleBackColor = true;
            this.btnSaveDorm.Click += new System.EventHandler(this.btnSaveDorm_Click);
            // 
            // btnDelDorm
            // 
            this.btnDelDorm.Location = new System.Drawing.Point(160, 580);
            this.btnDelDorm.Name = "btnDelDorm";
            this.btnDelDorm.Size = new System.Drawing.Size(120, 40);
            this.btnDelDorm.TabIndex = 2;
            this.btnDelDorm.Text = "행 삭제";
            this.btnDelDorm.UseVisualStyleBackColor = true;
            this.btnDelDorm.Click += new System.EventHandler(this.btnDelDorm_Click);
            // 
            // tabPageRoomMaster
            // 
            this.tabPageRoomMaster.Controls.Add(this.lblFilterDorm);
            this.tabPageRoomMaster.Controls.Add(this.cmbSelectDormForRoom);
            this.tabPageRoomMaster.Controls.Add(this.gridRooms);
            this.tabPageRoomMaster.Controls.Add(this.btnSaveRoom);
            this.tabPageRoomMaster.Controls.Add(this.btnDelRoom);
            this.tabPageRoomMaster.Location = new System.Drawing.Point(4, 34);
            this.tabPageRoomMaster.Name = "tabPageRoomMaster";
            this.tabPageRoomMaster.Size = new System.Drawing.Size(992, 662);
            this.tabPageRoomMaster.TabIndex = 2;
            this.tabPageRoomMaster.Text = "호실(Room) 관리";
            this.tabPageRoomMaster.UseVisualStyleBackColor = true;
            // 
            // lblFilterDorm
            // 
            this.lblFilterDorm.AutoSize = true;
            this.lblFilterDorm.Location = new System.Drawing.Point(20, 20);
            this.lblFilterDorm.Name = "lblFilterDorm";
            this.lblFilterDorm.Size = new System.Drawing.Size(128, 18);
            this.lblFilterDorm.TabIndex = 0;
            this.lblFilterDorm.Text = "기숙사동 필터:";
            // 
            // cmbSelectDormForRoom
            // 
            this.cmbSelectDormForRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSelectDormForRoom.FormattingEnabled = true;
            this.cmbSelectDormForRoom.Location = new System.Drawing.Point(150, 16);
            this.cmbSelectDormForRoom.Name = "cmbSelectDormForRoom";
            this.cmbSelectDormForRoom.Size = new System.Drawing.Size(200, 26);
            this.cmbSelectDormForRoom.TabIndex = 1;
            this.cmbSelectDormForRoom.SelectedIndexChanged += new System.EventHandler(this.cmbSelectDormForRoom_SelectedIndexChanged);
            // 
            // gridRooms
            // 
            this.gridRooms.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRooms.Location = new System.Drawing.Point(20, 60);
            this.gridRooms.Name = "gridRooms";
            this.gridRooms.RowHeadersWidth = 62;
            this.gridRooms.RowTemplate.Height = 30;
            this.gridRooms.Size = new System.Drawing.Size(950, 490);
            this.gridRooms.TabIndex = 2;
            // 
            // btnSaveRoom
            // 
            this.btnSaveRoom.Location = new System.Drawing.Point(20, 580);
            this.btnSaveRoom.Name = "btnSaveRoom";
            this.btnSaveRoom.Size = new System.Drawing.Size(120, 40);
            this.btnSaveRoom.TabIndex = 3;
            this.btnSaveRoom.Text = "저장";
            this.btnSaveRoom.UseVisualStyleBackColor = true;
            this.btnSaveRoom.Click += new System.EventHandler(this.btnSaveRoom_Click);
            // 
            // btnDelRoom
            // 
            this.btnDelRoom.Location = new System.Drawing.Point(160, 580);
            this.btnDelRoom.Name = "btnDelRoom";
            this.btnDelRoom.Size = new System.Drawing.Size(120, 40);
            this.btnDelRoom.TabIndex = 4;
            this.btnDelRoom.Text = "행 삭제";
            this.btnDelRoom.UseVisualStyleBackColor = true;
            this.btnDelRoom.Click += new System.EventHandler(this.btnDelRoom_Click);
            // 
            // UC_Admin_Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabAdminSettings);
            this.Name = "UC_Admin_Settings";
            this.Size = new System.Drawing.Size(1000, 700);
            this.tabAdminSettings.ResumeLayout(false);
            this.tabPageTerm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridTerms)).EndInit();
            this.tabPageDormitory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDormitories)).EndInit();
            this.tabPageRoomMaster.ResumeLayout(false);
            this.tabPageRoomMaster.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}