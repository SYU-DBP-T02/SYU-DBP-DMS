namespace SYU_DBP_DMS_1_1
{
    partial class Form1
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

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.mainStatusStrip = new System.Windows.Forms.StatusStrip();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMenuAdmin = new System.Windows.Forms.Label();
            this.btnAdminSettings = new System.Windows.Forms.Button();
            this.btnStudentManage = new System.Windows.Forms.Button();
            this.btnAssignStatus = new System.Windows.Forms.Button();
            this.btnAssignManage = new System.Windows.Forms.Button();
            this.lblMenuRollCall = new System.Windows.Forms.Label();
            this.btnLeaveManage = new System.Windows.Forms.Button();
            this.btnRollCallProcess = new System.Windows.Forms.Button();
            this.btnRollCallStats = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.uc_RollCall_Stats1 = new SYU_DBP_DMS_1_1.UC_RollCall_Stats();
            this.uc_RollCall_Process1 = new SYU_DBP_DMS_1_1.UC_RollCall_Process();
            this.uc_Leave_Manage1 = new SYU_DBP_DMS_1_1.UC_Leave_Manage();
            this.uc_Assignment_Manage1 = new SYU_DBP_DMS_1_1.UC_Assignment_Manage();
            this.uc_Assignment_Status1 = new SYU_DBP_DMS_1_1.UC_Assignment_Status();
            this.uc_Student1 = new SYU_DBP_DMS_1_1.UC_Student();
            this.uc_Admin_Settings1 = new SYU_DBP_DMS_1_1.UC_Admin_Settings();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.flowNav.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenu
            // 
            this.mainMenu.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.mainMenu.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Size = new System.Drawing.Size(1399, 24);
            this.mainMenu.TabIndex = 0;
            // 
            // mainStatusStrip
            // 
            this.mainStatusStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.mainStatusStrip.Location = new System.Drawing.Point(0, 980);
            this.mainStatusStrip.Name = "mainStatusStrip";
            this.mainStatusStrip.Size = new System.Drawing.Size(1399, 22);
            this.mainStatusStrip.TabIndex = 1;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 24);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.flowNav);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.panelContent);
            this.splitMain.Size = new System.Drawing.Size(1399, 956);
            this.splitMain.SplitterDistance = 250;
            this.splitMain.TabIndex = 2;
            // 
            // flowNav
            // 
            this.flowNav.AutoScroll = true;
            this.flowNav.Controls.Add(this.lblMenuAdmin);
            this.flowNav.Controls.Add(this.btnAdminSettings);
            this.flowNav.Controls.Add(this.btnStudentManage);
            this.flowNav.Controls.Add(this.btnAssignStatus);
            this.flowNav.Controls.Add(this.btnAssignManage);
            this.flowNav.Controls.Add(this.lblMenuRollCall);
            this.flowNav.Controls.Add(this.btnLeaveManage);
            this.flowNav.Controls.Add(this.btnRollCallProcess);
            this.flowNav.Controls.Add(this.btnRollCallStats);
            this.flowNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowNav.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowNav.Location = new System.Drawing.Point(0, 0);
            this.flowNav.Name = "flowNav";
            this.flowNav.Size = new System.Drawing.Size(250, 956);
            this.flowNav.TabIndex = 0;
            this.flowNav.WrapContents = false;
            // 
            // lblMenuAdmin
            // 
            this.lblMenuAdmin.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold);
            this.lblMenuAdmin.Location = new System.Drawing.Point(3, 10);
            this.lblMenuAdmin.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
            this.lblMenuAdmin.Name = "lblMenuAdmin";
            this.lblMenuAdmin.Size = new System.Drawing.Size(220, 30);
            this.lblMenuAdmin.TabIndex = 0;
            this.lblMenuAdmin.Text = "■ 관리업무";
            // 
            // btnAdminSettings
            // 
            this.btnAdminSettings.Location = new System.Drawing.Point(15, 53);
            this.btnAdminSettings.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnAdminSettings.Name = "btnAdminSettings";
            this.btnAdminSettings.Size = new System.Drawing.Size(200, 40);
            this.btnAdminSettings.TabIndex = 0;
            this.btnAdminSettings.Text = "기숙사 정보 관리";
            this.btnAdminSettings.UseVisualStyleBackColor = true;
            this.btnAdminSettings.Click += new System.EventHandler(this.btnAdminSettings_Click);
            // 
            // btnStudentManage
            // 
            this.btnStudentManage.Location = new System.Drawing.Point(15, 99);
            this.btnStudentManage.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnStudentManage.Name = "btnStudentManage";
            this.btnStudentManage.Size = new System.Drawing.Size(200, 40);
            this.btnStudentManage.TabIndex = 1;
            this.btnStudentManage.Text = "기숙사생 관리";
            this.btnStudentManage.UseVisualStyleBackColor = true;
            this.btnStudentManage.Click += new System.EventHandler(this.btnStudentManage_Click);
            // 
            // btnAssignStatus
            // 
            this.btnAssignStatus.Location = new System.Drawing.Point(15, 145);
            this.btnAssignStatus.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnAssignStatus.Name = "btnAssignStatus";
            this.btnAssignStatus.Size = new System.Drawing.Size(200, 40);
            this.btnAssignStatus.TabIndex = 2;
            this.btnAssignStatus.Text = "기숙사생 생활관 조회";
            this.btnAssignStatus.UseVisualStyleBackColor = true;
            this.btnAssignStatus.Click += new System.EventHandler(this.btnAssignStatus_Click);
            // 
            // btnAssignManage
            // 
            this.btnAssignManage.Location = new System.Drawing.Point(15, 191);
            this.btnAssignManage.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnAssignManage.Name = "btnAssignManage";
            this.btnAssignManage.Size = new System.Drawing.Size(200, 40);
            this.btnAssignManage.TabIndex = 3;
            this.btnAssignManage.Text = "기숙사생 생활관 배정";
            this.btnAssignManage.UseVisualStyleBackColor = true;
            this.btnAssignManage.Click += new System.EventHandler(this.btnAssignManage_Click);
            // 
            // lblMenuRollCall
            // 
            this.lblMenuRollCall.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold);
            this.lblMenuRollCall.Location = new System.Drawing.Point(3, 244);
            this.lblMenuRollCall.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
            this.lblMenuRollCall.Name = "lblMenuRollCall";
            this.lblMenuRollCall.Size = new System.Drawing.Size(220, 30);
            this.lblMenuRollCall.TabIndex = 4;
            this.lblMenuRollCall.Text = "■ 사감업무";
            // 
            // btnLeaveManage
            // 
            this.btnLeaveManage.Location = new System.Drawing.Point(15, 287);
            this.btnLeaveManage.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnLeaveManage.Name = "btnLeaveManage";
            this.btnLeaveManage.Size = new System.Drawing.Size(200, 40);
            this.btnLeaveManage.TabIndex = 4;
            this.btnLeaveManage.Text = "외박 신청 관리";
            this.btnLeaveManage.UseVisualStyleBackColor = true;
            this.btnLeaveManage.Click += new System.EventHandler(this.btnLeaveManage_Click);
            // 
            // btnRollCallProcess
            // 
            this.btnRollCallProcess.Location = new System.Drawing.Point(15, 333);
            this.btnRollCallProcess.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnRollCallProcess.Name = "btnRollCallProcess";
            this.btnRollCallProcess.Size = new System.Drawing.Size(200, 40);
            this.btnRollCallProcess.TabIndex = 5;
            this.btnRollCallProcess.Text = "점호 결과 처리";
            this.btnRollCallProcess.UseVisualStyleBackColor = true;
            this.btnRollCallProcess.Click += new System.EventHandler(this.btnRollCallProcess_Click);
            // 
            // btnRollCallStats
            // 
            this.btnRollCallStats.Location = new System.Drawing.Point(15, 379);
            this.btnRollCallStats.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnRollCallStats.Name = "btnRollCallStats";
            this.btnRollCallStats.Size = new System.Drawing.Size(200, 40);
            this.btnRollCallStats.TabIndex = 6;
            this.btnRollCallStats.Text = "점호 결과 조회";
            this.btnRollCallStats.UseVisualStyleBackColor = true;
            this.btnRollCallStats.Click += new System.EventHandler(this.btnRollCallStats_Click);
            // 
            // panelContent
            // 
            this.panelContent.Controls.Add(this.uc_RollCall_Stats1);
            this.panelContent.Controls.Add(this.uc_RollCall_Process1);
            this.panelContent.Controls.Add(this.uc_Leave_Manage1);
            this.panelContent.Controls.Add(this.uc_Assignment_Manage1);
            this.panelContent.Controls.Add(this.uc_Assignment_Status1);
            this.panelContent.Controls.Add(this.uc_Student1);
            this.panelContent.Controls.Add(this.uc_Admin_Settings1);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1145, 956);
            this.panelContent.TabIndex = 0;
            // 
            // uc_RollCall_Stats1
            // 
            this.uc_RollCall_Stats1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_RollCall_Stats1.Location = new System.Drawing.Point(0, 0);
            this.uc_RollCall_Stats1.Name = "uc_RollCall_Stats1";
            this.uc_RollCall_Stats1.Size = new System.Drawing.Size(1145, 956);
            this.uc_RollCall_Stats1.TabIndex = 6;
            this.uc_RollCall_Stats1.Visible = false;
            // 
            // uc_RollCall_Process1
            // 
            this.uc_RollCall_Process1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_RollCall_Process1.Location = new System.Drawing.Point(0, 0);
            this.uc_RollCall_Process1.Name = "uc_RollCall_Process1";
            this.uc_RollCall_Process1.Size = new System.Drawing.Size(1145, 956);
            this.uc_RollCall_Process1.TabIndex = 5;
            this.uc_RollCall_Process1.Visible = false;
            // 
            // uc_Leave_Manage1
            // 
            this.uc_Leave_Manage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_Leave_Manage1.Location = new System.Drawing.Point(0, 0);
            this.uc_Leave_Manage1.Name = "uc_Leave_Manage1";
            this.uc_Leave_Manage1.Size = new System.Drawing.Size(1145, 956);
            this.uc_Leave_Manage1.TabIndex = 4;
            this.uc_Leave_Manage1.Visible = false;
            // 
            // uc_Assignment_Manage1
            // 
            this.uc_Assignment_Manage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_Assignment_Manage1.Location = new System.Drawing.Point(0, 0);
            this.uc_Assignment_Manage1.Name = "uc_Assignment_Manage1";
            this.uc_Assignment_Manage1.Size = new System.Drawing.Size(1145, 956);
            this.uc_Assignment_Manage1.TabIndex = 3;
            this.uc_Assignment_Manage1.Visible = false;
            // 
            // uc_Assignment_Status1
            // 
            this.uc_Assignment_Status1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_Assignment_Status1.Location = new System.Drawing.Point(0, 0);
            this.uc_Assignment_Status1.Name = "uc_Assignment_Status1";
            this.uc_Assignment_Status1.Size = new System.Drawing.Size(1145, 956);
            this.uc_Assignment_Status1.TabIndex = 2;
            this.uc_Assignment_Status1.Visible = false;
            // 
            // uc_Student1
            // 
            this.uc_Student1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_Student1.Location = new System.Drawing.Point(0, 0);
            this.uc_Student1.Name = "uc_Student1";
            this.uc_Student1.Size = new System.Drawing.Size(1145, 956);
            this.uc_Student1.TabIndex = 1;
            this.uc_Student1.Visible = false;
            // 
            // uc_Admin_Settings1
            // 
            this.uc_Admin_Settings1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uc_Admin_Settings1.Location = new System.Drawing.Point(0, 0);
            this.uc_Admin_Settings1.Name = "uc_Admin_Settings1";
            this.uc_Admin_Settings1.Size = new System.Drawing.Size(1145, 956);
            this.uc_Admin_Settings1.TabIndex = 0;
            this.uc_Admin_Settings1.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1399, 1002);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.mainStatusStrip);
            this.Controls.Add(this.mainMenu);
            this.MainMenuStrip = this.mainMenu;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "기숙사 통합 관리 시스템";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.flowNav.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.StatusStrip mainStatusStrip;

        // 4. 컨트롤 변수 선언
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.FlowLayoutPanel flowNav;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblMenuAdmin;
        private System.Windows.Forms.Button btnAdminSettings;
        private System.Windows.Forms.Button btnStudentManage;
        private System.Windows.Forms.Button btnAssignStatus;
        private System.Windows.Forms.Button btnAssignManage;
        private System.Windows.Forms.Label lblMenuRollCall;
        private System.Windows.Forms.Button btnLeaveManage;
        private System.Windows.Forms.Button btnRollCallProcess;
        private System.Windows.Forms.Button btnRollCallStats;

        // 5. 7개의 UserControl 변수 선언
        // (네임스페이스 SYU_DBP_DMS_1_1 내에 해당 클래스들이 존재해야 함)
        private UC_Admin_Settings uc_Admin_Settings1;
        private UC_Student uc_Student1;
        private UC_Assignment_Status uc_Assignment_Status1;
        private UC_Assignment_Manage uc_Assignment_Manage1;
        private UC_Leave_Manage uc_Leave_Manage1;
        private UC_RollCall_Process uc_RollCall_Process1;
        private UC_RollCall_Stats uc_RollCall_Stats1;
    }
}