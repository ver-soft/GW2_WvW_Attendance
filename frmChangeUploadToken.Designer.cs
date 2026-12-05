namespace GW2_WvW_Attendance_Uploader
{
    partial class frmChangeUploadToken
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
            lblUploadToken = new Label();
            txtUploadToken = new TextBox();
            cmdOk = new Button();
            cmdCancel = new Button();
            SuspendLayout();
            // 
            // lblUploadToken
            // 
            lblUploadToken.AutoSize = true;
            lblUploadToken.Location = new Point(12, 20);
            lblUploadToken.Name = "lblUploadToken";
            lblUploadToken.Size = new Size(83, 15);
            lblUploadToken.TabIndex = 0;
            lblUploadToken.Text = "Upload Token:";
            // 
            // txtUploadToken
            // 
            txtUploadToken.Location = new Point(101, 17);
            txtUploadToken.Name = "txtUploadToken";
            txtUploadToken.Size = new Size(569, 23);
            txtUploadToken.TabIndex = 1;
            txtUploadToken.TextChanged += txtUploadToken_TextChanged;
            // 
            // cmdOk
            // 
            cmdOk.Enabled = false;
            cmdOk.Location = new Point(514, 46);
            cmdOk.Name = "cmdOk";
            cmdOk.Size = new Size(75, 23);
            cmdOk.TabIndex = 2;
            cmdOk.Text = "&Ok";
            cmdOk.UseVisualStyleBackColor = true;
            cmdOk.Click += cmdOk_Click;
            // 
            // cmdCancel
            // 
            cmdCancel.Location = new Point(595, 46);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(75, 23);
            cmdCancel.TabIndex = 3;
            cmdCancel.Text = "&Cancel";
            cmdCancel.UseVisualStyleBackColor = true;
            cmdCancel.Click += cmdCancel_Click;
            // 
            // frmChangeUploadToken
            // 
            AcceptButton = cmdOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cmdCancel;
            ClientSize = new Size(673, 71);
            ControlBox = false;
            Controls.Add(cmdCancel);
            Controls.Add(cmdOk);
            Controls.Add(txtUploadToken);
            Controls.Add(lblUploadToken);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmChangeUploadToken";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Update Upload Token";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUploadToken;
        private TextBox txtUploadToken;
        private Button cmdOk;
        private Button cmdCancel;
    }
}