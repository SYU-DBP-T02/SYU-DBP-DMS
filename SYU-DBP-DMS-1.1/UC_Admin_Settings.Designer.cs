namespace SYU_DBP_DMS_1_1
{
    partial class UC_Admin_Settings
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabAdminSettings;
        private System.Windows.Forms.TabPage tabPageTerm;
        private System.Windows.Forms.TabPage tabPageDormitory;
        private System.Windows.Forms.TabPage tabPageRoomMaster;

        private System.Windows.Forms.DataGridView gridTerms;
        private System.Windows.Forms.Button btnSaveTerm;
        private System.Windows.Forms.Button btnDelTerm;

        private System.Windows.Forms.DataGridView gridDormitories;
        private System.Windows.Forms.Button btnSaveDorm;
        private System.Windows.Forms.Button btnDelDorm;

        private System.Windows.Forms.DataGridView gridRooms;
        private System.Windows.Forms.Button btnSaveRoom;
        private System.Windows.Forms.Button btnDelRoom;
        private System.Windows.Forms.ComboBox cmbSelectDormForRoom;
        private System.Windows.Forms.Label lblFilterDorm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabAdminSettings = new System.Windows.Forms.TabControl();
            this.tabPageTerm = new System.Windows.Forms.TabPage();
            this.gridTerms = new System.Windows.Forms.DataGridView();
            this.btnSaveTerm = new System.Windows.Forms.Button();
            this.btnDelTerm = new System.Windows.Forms.Button();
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
            this.tabAdminSettings.Location = new System.Drawing.Point(0, 0);
            this.tabAdminSettings.Name = "tabAdminSettings";
            this.tabAdminSettings.SelectedIndex = 0;
            this.tabAdminSettings.Size = new System.Drawing.Size(1184, 692);
            this.tabAdminSettings.TabIndex = 0;
            // 
            // tabPageTerm
            // 
            this.tabPageTerm.Controls.Add(this.gridTerms);
            this.tabPageTerm.Controls.Add(this.btnSaveTerm);
            this.tabPageTerm.Controls.Add(this.btnDelTerm);
            this.tabPageTerm.Location = new System.Drawing.Point(4, 28);
            this.tabPageTerm.Name = "tabPageTerm";
            this.tabPageTerm.Size = new System.Drawing.Size(1176, 660);
            this.tabPageTerm.TabIndex = 0;
            this.tabPageTerm.Text = "학기(Term) 관리";
            // 
            // gridTerms
            // 
            this.gridTerms.ColumnHeadersHeight = 34;
            this.gridTerms.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridTerms.Location = new System.Drawing.Point(0, 0);
            this.gridTerms.Name = "gridTerms";
            this.gridTerms.RowHeadersWidth = 62;
            this.gridTerms.Size = new System.Drawing.Size(1176, 500);
            this.gridTerms.TabIndex = 0;
            // 
            // btnSaveTerm
            // 
            this.btnSaveTerm.Location = new System.Drawing.Point(20, 520);
            this.btnSaveTerm.Name = "btnSaveTerm";
            this.btnSaveTerm.Size = new System.Drawing.Size(100, 40);
            this.btnSaveTerm.TabIndex = 1;
            this.btnSaveTerm.Text = "저장";
            this.btnSaveTerm.Click += new System.EventHandler(this.btnSaveTerm_Click);
            // 
            // btnDelTerm
            // 
            this.btnDelTerm.Location = new System.Drawing.Point(130, 520);
            this.btnDelTerm.Name = "btnDelTerm";
            this.btnDelTerm.Size = new System.Drawing.Size(100, 40);
            this.btnDelTerm.TabIndex = 2;
            this.btnDelTerm.Text = "삭제";
            this.btnDelTerm.Click += new System.EventHandler(this.btnDelTerm_Click);
            // 
            // tabPageDormitory
            // 
            this.tabPageDormitory.Controls.Add(this.gridDormitories);
            this.tabPageDormitory.Controls.Add(this.btnSaveDorm);
            this.tabPageDormitory.Controls.Add(this.btnDelDorm);
            this.tabPageDormitory.Location = new System.Drawing.Point(4, 28);
            this.tabPageDormitory.Name = "tabPageDormitory";
            this.tabPageDormitory.Size = new System.Drawing.Size(192, 68);
            this.tabPageDormitory.TabIndex = 1;
            this.tabPageDormitory.Text = "기숙사동(Dormitory) 관리";
            // 
            // gridDormitories
            // 
            this.gridDormitories.ColumnHeadersHeight = 34;
            this.gridDormitories.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridDormitories.Location = new System.Drawing.Point(0, 0);
            this.gridDormitories.Name = "gridDormitories";
            this.gridDormitories.RowHeadersWidth = 62;
            this.gridDormitories.Size = new System.Drawing.Size(192, 500);
            this.gridDormitories.TabIndex = 0;
            // 
            // btnSaveDorm
            // 
            this.btnSaveDorm.Location = new System.Drawing.Point(20, 520);
            this.btnSaveDorm.Name = "btnSaveDorm";
            this.btnSaveDorm.Size = new System.Drawing.Size(100, 40);
            this.btnSaveDorm.TabIndex = 1;
            this.btnSaveDorm.Text = "저장";
            this.btnSaveDorm.Click += new System.EventHandler(this.btnSaveDorm_Click);
            // 
            // btnDelDorm
            // 
            this.btnDelDorm.Location = new System.Drawing.Point(130, 520);
            this.btnDelDorm.Name = "btnDelDorm";
            this.btnDelDorm.Size = new System.Drawing.Size(100, 40);
            this.btnDelDorm.TabIndex = 2;
            this.btnDelDorm.Text = "삭제";
            this.btnDelDorm.Click += new System.EventHandler(this.btnDelDorm_Click);
            // 
            // tabPageRoomMaster
            // 
            this.tabPageRoomMaster.Controls.Add(this.lblFilterDorm);
            this.tabPageRoomMaster.Controls.Add(this.cmbSelectDormForRoom);
            this.tabPageRoomMaster.Controls.Add(this.gridRooms);
            this.tabPageRoomMaster.Controls.Add(this.btnSaveRoom);
            this.tabPageRoomMaster.Controls.Add(this.btnDelRoom);
            this.tabPageRoomMaster.Location = new System.Drawing.Point(4, 28);
            this.tabPageRoomMaster.Name = "tabPageRoomMaster";
            this.tabPageRoomMaster.Size = new System.Drawing.Size(192, 68);
            this.tabPageRoomMaster.TabIndex = 2;
            this.tabPageRoomMaster.Text = "호실(Room) 관리";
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
            this.cmbSelectDormForRoom.Location = new System.Drawing.Point(130, 15);
            this.cmbSelectDormForRoom.Name = "cmbSelectDormForRoom";
            this.cmbSelectDormForRoom.Size = new System.Drawing.Size(200, 26);
            this.cmbSelectDormForRoom.TabIndex = 1;
            this.cmbSelectDormForRoom.SelectedIndexChanged += new System.EventHandler(this.cmbSelectDormForRoom_SelectedIndexChanged);
            // 
            // gridRooms
            // 
            this.gridRooms.ColumnHeadersHeight = 34;
            this.gridRooms.Location = new System.Drawing.Point(20, 60);
            this.gridRooms.Name = "gridRooms";
            this.gridRooms.RowHeadersWidth = 62;
            this.gridRooms.Size = new System.Drawing.Size(800, 440);
            this.gridRooms.TabIndex = 2;
            // 
            // btnSaveRoom
            // 
            this.btnSaveRoom.Location = new System.Drawing.Point(20, 520);
            this.btnSaveRoom.Name = "btnSaveRoom";
            this.btnSaveRoom.Size = new System.Drawing.Size(100, 40);
            this.btnSaveRoom.TabIndex = 3;
            this.btnSaveRoom.Text = "저장";
            this.btnSaveRoom.Click += new System.EventHandler(this.btnSaveRoom_Click);
            // 
            // btnDelRoom
            // 
            this.btnDelRoom.Location = new System.Drawing.Point(130, 520);
            this.btnDelRoom.Name = "btnDelRoom";
            this.btnDelRoom.Size = new System.Drawing.Size(100, 40);
            this.btnDelRoom.TabIndex = 4;
            this.btnDelRoom.Text = "삭제";
            this.btnDelRoom.Click += new System.EventHandler(this.btnDelRoom_Click);
            // 
            // UC_Admin_Settings
            // 
            this.Controls.Add(this.tabAdminSettings);
            this.Name = "UC_Admin_Settings";
            this.Size = new System.Drawing.Size(1184, 692);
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
    }
}