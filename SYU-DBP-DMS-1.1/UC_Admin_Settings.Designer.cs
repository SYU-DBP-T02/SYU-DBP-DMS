namespace SYU_DBP_DMS_1_1
{
    partial class UC_Admin_Settings
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayout;

        // Group 1: Terms
        private System.Windows.Forms.GroupBox grpTerm;
        private System.Windows.Forms.DataGridView gridTerms;
        private System.Windows.Forms.ContextMenuStrip cmsTerms;
        private System.Windows.Forms.ToolStripMenuItem tsmiTermAdd;
        private System.Windows.Forms.ToolStripMenuItem tsmiTermEdit;
        private System.Windows.Forms.ToolStripMenuItem tsmiTermDel;

        // Group 2: Dormitories
        private System.Windows.Forms.GroupBox grpDorm;
        private System.Windows.Forms.DataGridView gridDormitories;
        private System.Windows.Forms.ContextMenuStrip cmsDormitories;
        private System.Windows.Forms.ToolStripMenuItem tsmiDormAdd;
        private System.Windows.Forms.ToolStripMenuItem tsmiDormEdit;
        private System.Windows.Forms.ToolStripMenuItem tsmiDormDel;

        // Group 3: Rooms
        private System.Windows.Forms.GroupBox grpRoom;
        private System.Windows.Forms.Panel pnlRoomFilter;
        private System.Windows.Forms.Label lblDormFilter;
        private System.Windows.Forms.ComboBox cmbDormitoryFilter;
        private System.Windows.Forms.DataGridView gridRooms;
        private System.Windows.Forms.ContextMenuStrip cmsRooms;
        private System.Windows.Forms.ToolStripMenuItem tsmiRoomAdd;
        private System.Windows.Forms.ToolStripMenuItem tsmiRoomEdit;
        private System.Windows.Forms.ToolStripMenuItem tsmiRoomDel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.grpTerm = new System.Windows.Forms.GroupBox();
            this.gridTerms = new System.Windows.Forms.DataGridView();
            this.cmsTerms = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiTermAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTermEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTermDel = new System.Windows.Forms.ToolStripMenuItem();
            this.grpDorm = new System.Windows.Forms.GroupBox();
            this.gridDormitories = new System.Windows.Forms.DataGridView();
            this.cmsDormitories = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiDormAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDormEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDormDel = new System.Windows.Forms.ToolStripMenuItem();
            this.grpRoom = new System.Windows.Forms.GroupBox();
            this.gridRooms = new System.Windows.Forms.DataGridView();
            this.cmsRooms = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiRoomAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRoomEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRoomDel = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlRoomFilter = new System.Windows.Forms.Panel();
            this.lblDormFilter = new System.Windows.Forms.Label();
            this.cmbDormitoryFilter = new System.Windows.Forms.ComboBox();
            this.tableLayout.SuspendLayout();
            this.grpTerm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTerms)).BeginInit();
            this.cmsTerms.SuspendLayout();
            this.grpDorm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDormitories)).BeginInit();
            this.cmsDormitories.SuspendLayout();
            this.grpRoom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).BeginInit();
            this.cmsRooms.SuspendLayout();
            this.pnlRoomFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayout
            // 
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.Controls.Add(this.grpTerm, 0, 0);
            this.tableLayout.Controls.Add(this.grpDorm, 1, 0);
            this.tableLayout.Controls.Add(this.grpRoom, 0, 1);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.Location = new System.Drawing.Point(0, 0);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.RowCount = 2;
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.Size = new System.Drawing.Size(1200, 700);
            this.tableLayout.TabIndex = 3;
            // 
            // grpTerm
            // 
            this.grpTerm.Controls.Add(this.gridTerms);
            this.grpTerm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTerm.Location = new System.Drawing.Point(3, 3);
            this.grpTerm.Name = "grpTerm";
            this.grpTerm.Size = new System.Drawing.Size(594, 344);
            this.grpTerm.TabIndex = 0;
            this.grpTerm.TabStop = false;
            this.grpTerm.Text = "학기 관리 (우클릭 메뉴)";
            // 
            // gridTerms
            // 
            this.gridTerms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTerms.ColumnHeadersHeight = 34;
            this.gridTerms.ContextMenuStrip = this.cmsTerms;
            this.gridTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTerms.Location = new System.Drawing.Point(3, 24);
            this.gridTerms.MultiSelect = false;
            this.gridTerms.Name = "gridTerms";
            this.gridTerms.ReadOnly = true;
            this.gridTerms.RowHeadersWidth = 62;
            this.gridTerms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTerms.Size = new System.Drawing.Size(588, 317);
            this.gridTerms.TabIndex = 0;
            // 
            // cmsTerms
            // 
            this.cmsTerms.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsTerms.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiTermAdd,
            this.tsmiTermEdit,
            this.tsmiTermDel});
            this.cmsTerms.Name = "cmsTerms";
            this.cmsTerms.Size = new System.Drawing.Size(163, 100);
            // 
            // tsmiTermAdd
            // 
            this.tsmiTermAdd.Name = "tsmiTermAdd";
            this.tsmiTermAdd.Size = new System.Drawing.Size(162, 32);
            this.tsmiTermAdd.Text = "신규 등록";
            this.tsmiTermAdd.Click += new System.EventHandler(this.tsmiTermAdd_Click);
            // 
            // tsmiTermEdit
            // 
            this.tsmiTermEdit.Name = "tsmiTermEdit";
            this.tsmiTermEdit.Size = new System.Drawing.Size(162, 32);
            this.tsmiTermEdit.Text = "선택 수정";
            this.tsmiTermEdit.Click += new System.EventHandler(this.tsmiTermEdit_Click);
            // 
            // tsmiTermDel
            // 
            this.tsmiTermDel.Name = "tsmiTermDel";
            this.tsmiTermDel.Size = new System.Drawing.Size(162, 32);
            this.tsmiTermDel.Text = "선택 삭제";
            this.tsmiTermDel.Click += new System.EventHandler(this.tsmiTermDel_Click);
            // 
            // grpDorm
            // 
            this.grpDorm.Controls.Add(this.gridDormitories);
            this.grpDorm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDorm.Location = new System.Drawing.Point(603, 3);
            this.grpDorm.Name = "grpDorm";
            this.grpDorm.Size = new System.Drawing.Size(594, 344);
            this.grpDorm.TabIndex = 1;
            this.grpDorm.TabStop = false;
            this.grpDorm.Text = "기숙사동 관리 (우클릭 메뉴)";
            // 
            // gridDormitories
            // 
            this.gridDormitories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDormitories.ColumnHeadersHeight = 34;
            this.gridDormitories.ContextMenuStrip = this.cmsDormitories;
            this.gridDormitories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDormitories.Location = new System.Drawing.Point(3, 24);
            this.gridDormitories.MultiSelect = false;
            this.gridDormitories.Name = "gridDormitories";
            this.gridDormitories.ReadOnly = true;
            this.gridDormitories.RowHeadersWidth = 62;
            this.gridDormitories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDormitories.Size = new System.Drawing.Size(588, 317);
            this.gridDormitories.TabIndex = 0;
            // 
            // cmsDormitories
            // 
            this.cmsDormitories.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsDormitories.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiDormAdd,
            this.tsmiDormEdit,
            this.tsmiDormDel});
            this.cmsDormitories.Name = "cmsDormitories";
            this.cmsDormitories.Size = new System.Drawing.Size(163, 100);
            // 
            // tsmiDormAdd
            // 
            this.tsmiDormAdd.Name = "tsmiDormAdd";
            this.tsmiDormAdd.Size = new System.Drawing.Size(162, 32);
            this.tsmiDormAdd.Text = "신규 등록";
            this.tsmiDormAdd.Click += new System.EventHandler(this.tsmiDormAdd_Click);
            // 
            // tsmiDormEdit
            // 
            this.tsmiDormEdit.Name = "tsmiDormEdit";
            this.tsmiDormEdit.Size = new System.Drawing.Size(162, 32);
            this.tsmiDormEdit.Text = "선택 수정";
            this.tsmiDormEdit.Click += new System.EventHandler(this.tsmiDormEdit_Click);
            // 
            // tsmiDormDel
            // 
            this.tsmiDormDel.Name = "tsmiDormDel";
            this.tsmiDormDel.Size = new System.Drawing.Size(162, 32);
            this.tsmiDormDel.Text = "선택 삭제";
            this.tsmiDormDel.Click += new System.EventHandler(this.tsmiDormDel_Click);
            // 
            // grpRoom
            // 
            this.tableLayout.SetColumnSpan(this.grpRoom, 2);
            this.grpRoom.Controls.Add(this.gridRooms);
            this.grpRoom.Controls.Add(this.pnlRoomFilter);
            this.grpRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRoom.Location = new System.Drawing.Point(3, 353);
            this.grpRoom.Name = "grpRoom";
            this.grpRoom.Size = new System.Drawing.Size(1194, 344);
            this.grpRoom.TabIndex = 2;
            this.grpRoom.TabStop = false;
            this.grpRoom.Text = "호실 관리 (우클릭 메뉴)";
            // 
            // gridRooms
            // 
            this.gridRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridRooms.ColumnHeadersHeight = 34;
            this.gridRooms.ContextMenuStrip = this.cmsRooms;
            this.gridRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRooms.Location = new System.Drawing.Point(3, 64);
            this.gridRooms.MultiSelect = false;
            this.gridRooms.Name = "gridRooms";
            this.gridRooms.ReadOnly = true;
            this.gridRooms.RowHeadersWidth = 62;
            this.gridRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRooms.Size = new System.Drawing.Size(1188, 277);
            this.gridRooms.TabIndex = 0;
            // 
            // cmsRooms
            // 
            this.cmsRooms.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsRooms.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiRoomAdd,
            this.tsmiRoomEdit,
            this.tsmiRoomDel});
            this.cmsRooms.Name = "cmsRooms";
            this.cmsRooms.Size = new System.Drawing.Size(163, 100);
            // 
            // tsmiRoomAdd
            // 
            this.tsmiRoomAdd.Name = "tsmiRoomAdd";
            this.tsmiRoomAdd.Size = new System.Drawing.Size(162, 32);
            this.tsmiRoomAdd.Text = "신규 등록";
            this.tsmiRoomAdd.Click += new System.EventHandler(this.tsmiRoomAdd_Click);
            // 
            // tsmiRoomEdit
            // 
            this.tsmiRoomEdit.Name = "tsmiRoomEdit";
            this.tsmiRoomEdit.Size = new System.Drawing.Size(162, 32);
            this.tsmiRoomEdit.Text = "선택 수정";
            this.tsmiRoomEdit.Click += new System.EventHandler(this.tsmiRoomEdit_Click);
            // 
            // tsmiRoomDel
            // 
            this.tsmiRoomDel.Name = "tsmiRoomDel";
            this.tsmiRoomDel.Size = new System.Drawing.Size(162, 32);
            this.tsmiRoomDel.Text = "선택 삭제";
            this.tsmiRoomDel.Click += new System.EventHandler(this.tsmiRoomDel_Click);
            // 
            // pnlRoomFilter
            // 
            this.pnlRoomFilter.Controls.Add(this.lblDormFilter);
            this.pnlRoomFilter.Controls.Add(this.cmbDormitoryFilter);
            this.pnlRoomFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRoomFilter.Location = new System.Drawing.Point(3, 24);
            this.pnlRoomFilter.Name = "pnlRoomFilter";
            this.pnlRoomFilter.Size = new System.Drawing.Size(1188, 40);
            this.pnlRoomFilter.TabIndex = 1;
            // 
            // lblDormFilter
            // 
            this.lblDormFilter.AutoSize = true;
            this.lblDormFilter.Location = new System.Drawing.Point(5, 12);
            this.lblDormFilter.Name = "lblDormFilter";
            this.lblDormFilter.Size = new System.Drawing.Size(74, 18);
            this.lblDormFilter.TabIndex = 0;
            this.lblDormFilter.Text = "동 선택:";
            // 
            // cmbDormitoryFilter
            // 
            this.cmbDormitoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDormitoryFilter.Location = new System.Drawing.Point(85, 8);
            this.cmbDormitoryFilter.Name = "cmbDormitoryFilter";
            this.cmbDormitoryFilter.Size = new System.Drawing.Size(150, 26);
            this.cmbDormitoryFilter.TabIndex = 1;
            // 
            // UC_Admin_Settings
            // 
            this.Controls.Add(this.tableLayout);
            this.Name = "UC_Admin_Settings";
            this.Size = new System.Drawing.Size(1200, 700);
            this.tableLayout.ResumeLayout(false);
            this.grpTerm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridTerms)).EndInit();
            this.cmsTerms.ResumeLayout(false);
            this.grpDorm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDormitories)).EndInit();
            this.cmsDormitories.ResumeLayout(false);
            this.grpRoom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).EndInit();
            this.cmsRooms.ResumeLayout(false);
            this.pnlRoomFilter.ResumeLayout(false);
            this.pnlRoomFilter.PerformLayout();
            this.ResumeLayout(false);

        }


    }
}