namespace SYU_DBP_DMS_1_1
{
    partial class UC_Admin_Settings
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
            this.tabAdminSettings = new System.Windows.Forms.TabControl();
            this.tabPageTerm = new System.Windows.Forms.TabPage();
            this.tabPageDormitory = new System.Windows.Forms.TabPage();
            this.tabPageRoomMaster = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabAdminSettings.SuspendLayout();
            this.tabPageTerm.SuspendLayout();
            this.tabPageDormitory.SuspendLayout();
            this.tabPageRoomMaster.SuspendLayout();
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
            this.tabAdminSettings.Size = new System.Drawing.Size(1145, 956);
            this.tabAdminSettings.TabIndex = 0;
            // 
            // tabPageTerm
            // 
            this.tabPageTerm.Controls.Add(this.label1);
            this.tabPageTerm.Location = new System.Drawing.Point(4, 28);
            this.tabPageTerm.Name = "tabPageTerm";
            this.tabPageTerm.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTerm.Size = new System.Drawing.Size(1137, 924);
            this.tabPageTerm.TabIndex = 0;
            this.tabPageTerm.Text = "(B1c) 학기 관리";
            this.tabPageTerm.UseVisualStyleBackColor = true;
            // 
            // tabPageDormitory
            // 
            this.tabPageDormitory.Controls.Add(this.label2);
            this.tabPageDormitory.Location = new System.Drawing.Point(4, 28);
            this.tabPageDormitory.Name = "tabPageDormitory";
            this.tabPageDormitory.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDormitory.Size = new System.Drawing.Size(1137, 924);
            this.tabPageDormitory.TabIndex = 1;
            this.tabPageDormitory.Text = "(B1a) 기숙사동 관리";
            this.tabPageDormitory.UseVisualStyleBackColor = true;
            // 
            // tabPageRoomMaster
            // 
            this.tabPageRoomMaster.Controls.Add(this.label3);
            this.tabPageRoomMaster.Location = new System.Drawing.Point(4, 28);
            this.tabPageRoomMaster.Name = "tabPageRoomMaster";
            this.tabPageRoomMaster.Size = new System.Drawing.Size(1137, 924);
            this.tabPageRoomMaster.TabIndex = 2;
            this.tabPageRoomMaster.Text = "(B1b) 호실 관리";
            this.tabPageRoomMaster.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 16F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(50, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(813, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "B 개발자가 이 탭을 디자인합니다 (B1c: 학기 관리)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 16F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(50, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(871, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "B 개발자가 이 탭을 디자인합니다 (B1a: 기숙사동 관리)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 16F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(50, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(813, 32);
            this.label3.TabIndex = 1;
            this.label3.Text = "B 개발자가 이 탭을 디자인합니다 (B1b: 호실 관리)";
            // 
            // UC_Admin_Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabAdminSettings);
            this.Name = "UC_Admin_Settings";
            this.Size = new System.Drawing.Size(1145, 956);
            this.tabAdminSettings.ResumeLayout(false);
            this.tabPageTerm.ResumeLayout(false);
            this.tabPageTerm.PerformLayout();
            this.tabPageDormitory.ResumeLayout(false);
            this.tabPageDormitory.PerformLayout();
            this.tabPageRoomMaster.ResumeLayout(false);
            this.tabPageRoomMaster.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.TabControl tabAdminSettings;
        private System.Windows.Forms.TabPage tabPageTerm;
        private System.Windows.Forms.TabPage tabPageDormitory;
        private System.Windows.Forms.TabPage tabPageRoomMaster;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}