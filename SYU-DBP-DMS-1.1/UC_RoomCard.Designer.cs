namespace SYU_DBP_DMS_1_1
{
    partial class UC_RoomCard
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
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.panelBeds = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblRoomNo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRoomNo.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRoomNo.ForeColor = System.Drawing.Color.White;
            this.lblRoomNo.Location = new System.Drawing.Point(0, 0);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Size = new System.Drawing.Size(178, 35);
            this.lblRoomNo.TabIndex = 0;
            this.lblRoomNo.Text = "000호";
            this.lblRoomNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelBeds
            // 
            this.panelBeds.BackColor = System.Drawing.Color.White;
            this.panelBeds.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBeds.Location = new System.Drawing.Point(0, 35);
            this.panelBeds.Name = "panelBeds";
            this.panelBeds.Padding = new System.Windows.Forms.Padding(5);
            this.panelBeds.Size = new System.Drawing.Size(178, 169);
            this.panelBeds.TabIndex = 1;
            // 
            // UC_RoomCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.panelBeds);
            this.Controls.Add(this.lblRoomNo);
            this.Name = "UC_RoomCard";
            this.Size = new System.Drawing.Size(178, 204);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblRoomNo;
        public System.Windows.Forms.Panel panelBeds; // 외부 접근을 위해 public으로 설정하는 경우도 있으나, 메서드로 제어하므로 private도 무방
    }
}