namespace GW2_WvW_Attendance_Uploader
{
    partial class frmLoading
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picLoading = new PictureBox();
            lblTitle = new Label();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)picLoading).BeginInit();
            SuspendLayout();
            // 
            // picLoading
            // 
            picLoading.BackgroundImageLayout = ImageLayout.None;
            picLoading.Dock = DockStyle.Fill;
            picLoading.Image = Properties.Resources.cnh6jfkio9vg1;
            picLoading.Location = new Point(0, 0);
            picLoading.Name = "picLoading";
            picLoading.Size = new Size(584, 304);
            picLoading.SizeMode = PictureBoxSizeMode.StretchImage;
            picLoading.TabIndex = 0;
            picLoading.TabStop = false;
            picLoading.UseWaitCursor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.Control;
            lblTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(111, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(466, 40);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "GW2 WvW Attendance Uploader";
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(0, 281);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(584, 23);
            lblStatus.TabIndex = 2;
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmLoading
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 304);
            ControlBox = false;
            Controls.Add(lblStatus);
            Controls.Add(lblTitle);
            Controls.Add(picLoading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmLoading";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmLoading_Load;
            ((System.ComponentModel.ISupportInitialize)picLoading).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picLoading;
        private Label lblTitle;
        private Label lblStatus;
    }
}