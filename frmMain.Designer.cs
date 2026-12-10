namespace GW2_WvW_Attendance_Uploader
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            grpArcDPS = new GroupBox();
            cmdModifyCombatFolder = new Button();
            lblCombatLogFolder = new Label();
            label2 = new Label();
            grpHygienAndPreferences = new GroupBox();
            chkStartMinimized = new CheckBox();
            chkShowInTaskbar = new CheckBox();
            chkAutoStartApp = new CheckBox();
            chkProcessFilesOnStartup = new CheckBox();
            grpProcessingInformation = new GroupBox();
            lblCombatFileErrors = new Label();
            lblTotalCombatLogsProcessed = new Label();
            lblCombatLogsToParse = new Label();
            label8 = new Label();
            label4 = new Label();
            cmdParse = new Button();
            grpGW2Configurations = new GroupBox();
            cmdSaveUploadToken = new Button();
            lblUploadToken = new Label();
            label3 = new Label();
            combatLogProcessTimer = new System.Windows.Forms.Timer(components);
            lblVersion = new Label();
            lblVersionMessage = new Label();
            cmdUpdateApplication = new Button();
            grpArcDPS.SuspendLayout();
            grpHygienAndPreferences.SuspendLayout();
            grpProcessingInformation.SuspendLayout();
            grpGW2Configurations.SuspendLayout();
            SuspendLayout();
            // 
            // grpArcDPS
            // 
            grpArcDPS.Controls.Add(cmdModifyCombatFolder);
            grpArcDPS.Controls.Add(lblCombatLogFolder);
            grpArcDPS.Controls.Add(label2);
            grpArcDPS.Location = new Point(12, 165);
            grpArcDPS.Name = "grpArcDPS";
            grpArcDPS.Size = new Size(671, 51);
            grpArcDPS.TabIndex = 3;
            grpArcDPS.TabStop = false;
            grpArcDPS.Text = "ArcDPS";
            // 
            // cmdModifyCombatFolder
            // 
            cmdModifyCombatFolder.Location = new Point(636, 18);
            cmdModifyCombatFolder.Name = "cmdModifyCombatFolder";
            cmdModifyCombatFolder.Size = new Size(29, 23);
            cmdModifyCombatFolder.TabIndex = 3;
            cmdModifyCombatFolder.Text = "...";
            cmdModifyCombatFolder.UseVisualStyleBackColor = true;
            cmdModifyCombatFolder.Click += cmdModifyCombatFolder_Click;
            // 
            // lblCombatLogFolder
            // 
            lblCombatLogFolder.AutoEllipsis = true;
            lblCombatLogFolder.BackColor = SystemColors.Window;
            lblCombatLogFolder.BorderStyle = BorderStyle.FixedSingle;
            lblCombatLogFolder.Location = new Point(134, 19);
            lblCombatLogFolder.Name = "lblCombatLogFolder";
            lblCombatLogFolder.Size = new Size(496, 20);
            lblCombatLogFolder.TabIndex = 2;
            lblCombatLogFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 22);
            label2.Name = "label2";
            label2.Size = new Size(112, 15);
            label2.TabIndex = 0;
            label2.Text = "Combat Log Folder:";
            // 
            // grpHygienAndPreferences
            // 
            grpHygienAndPreferences.Controls.Add(chkStartMinimized);
            grpHygienAndPreferences.Controls.Add(chkShowInTaskbar);
            grpHygienAndPreferences.Controls.Add(chkAutoStartApp);
            grpHygienAndPreferences.Controls.Add(chkProcessFilesOnStartup);
            grpHygienAndPreferences.Location = new Point(12, 233);
            grpHygienAndPreferences.Name = "grpHygienAndPreferences";
            grpHygienAndPreferences.Size = new Size(671, 100);
            grpHygienAndPreferences.TabIndex = 7;
            grpHygienAndPreferences.TabStop = false;
            grpHygienAndPreferences.Text = "Hygiene And Preferences";
            // 
            // chkStartMinimized
            // 
            chkStartMinimized.AutoSize = true;
            chkStartMinimized.Location = new Point(17, 39);
            chkStartMinimized.Name = "chkStartMinimized";
            chkStartMinimized.Size = new Size(252, 19);
            chkStartMinimized.TabIndex = 3;
            chkStartMinimized.Text = "Start application minimized (task tray only)";
            chkStartMinimized.UseVisualStyleBackColor = true;
            chkStartMinimized.CheckedChanged += chkStartMinimized_CheckedChanged;
            // 
            // chkShowInTaskbar
            // 
            chkShowInTaskbar.AutoSize = true;
            chkShowInTaskbar.Checked = true;
            chkShowInTaskbar.CheckState = CheckState.Checked;
            chkShowInTaskbar.Location = new Point(17, 56);
            chkShowInTaskbar.Name = "chkShowInTaskbar";
            chkShowInTaskbar.Size = new Size(109, 19);
            chkShowInTaskbar.TabIndex = 2;
            chkShowInTaskbar.Text = "Show in taskbar";
            chkShowInTaskbar.UseVisualStyleBackColor = true;
            chkShowInTaskbar.CheckedChanged += chkShowInTaskbar_CheckedChanged;
            // 
            // chkAutoStartApp
            // 
            chkAutoStartApp.AutoSize = true;
            chkAutoStartApp.Location = new Point(17, 22);
            chkAutoStartApp.Name = "chkAutoStartApp";
            chkAutoStartApp.Size = new Size(192, 19);
            chkAutoStartApp.TabIndex = 1;
            chkAutoStartApp.Text = "Auto run application on startup";
            chkAutoStartApp.UseVisualStyleBackColor = true;
            chkAutoStartApp.CheckedChanged += chkAutoStartApp_CheckedChanged;
            // 
            // chkProcessFilesOnStartup
            // 
            chkProcessFilesOnStartup.AutoSize = true;
            chkProcessFilesOnStartup.Location = new Point(17, 73);
            chkProcessFilesOnStartup.Name = "chkProcessFilesOnStartup";
            chkProcessFilesOnStartup.Size = new Size(526, 19);
            chkProcessFilesOnStartup.TabIndex = 0;
            chkProcessFilesOnStartup.Text = "Process any outstanding files automatically (on startup or when detected - on 30 second timer)";
            chkProcessFilesOnStartup.UseVisualStyleBackColor = true;
            chkProcessFilesOnStartup.CheckedChanged += chkProcessFilesOnStartup_CheckedChanged;
            // 
            // grpProcessingInformation
            // 
            grpProcessingInformation.Controls.Add(lblCombatFileErrors);
            grpProcessingInformation.Controls.Add(lblTotalCombatLogsProcessed);
            grpProcessingInformation.Controls.Add(lblCombatLogsToParse);
            grpProcessingInformation.Controls.Add(label8);
            grpProcessingInformation.Controls.Add(label4);
            grpProcessingInformation.Location = new Point(12, 12);
            grpProcessingInformation.Name = "grpProcessingInformation";
            grpProcessingInformation.Size = new Size(671, 64);
            grpProcessingInformation.TabIndex = 8;
            grpProcessingInformation.TabStop = false;
            grpProcessingInformation.Text = "Processing Information";
            // 
            // lblCombatFileErrors
            // 
            lblCombatFileErrors.ForeColor = Color.Red;
            lblCombatFileErrors.Location = new Point(318, 22);
            lblCombatFileErrors.Name = "lblCombatFileErrors";
            lblCombatFileErrors.Size = new Size(347, 32);
            lblCombatFileErrors.TabIndex = 7;
            // 
            // lblTotalCombatLogsProcessed
            // 
            lblTotalCombatLogsProcessed.AutoSize = true;
            lblTotalCombatLogsProcessed.Location = new Point(266, 39);
            lblTotalCombatLogsProcessed.Name = "lblTotalCombatLogsProcessed";
            lblTotalCombatLogsProcessed.Size = new Size(13, 15);
            lblTotalCombatLogsProcessed.TabIndex = 6;
            lblTotalCombatLogsProcessed.Text = "0";
            // 
            // lblCombatLogsToParse
            // 
            lblCombatLogsToParse.AutoSize = true;
            lblCombatLogsToParse.Location = new Point(266, 22);
            lblCombatLogsToParse.Name = "lblCombatLogsToParse";
            lblCombatLogsToParse.Size = new Size(13, 15);
            lblCombatLogsToParse.TabIndex = 5;
            lblCombatLogsToParse.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 39);
            label8.Name = "label8";
            label8.Size = new Size(201, 15);
            label8.TabIndex = 2;
            label8.Text = "Combat Log Files Processed To Date:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 22);
            label4.Name = "label4";
            label4.Size = new Size(230, 15);
            label4.TabIndex = 0;
            label4.Text = "Outstanding Combat Log Files To Process:";
            // 
            // cmdParse
            // 
            cmdParse.Location = new Point(445, 351);
            cmdParse.Name = "cmdParse";
            cmdParse.Size = new Size(238, 23);
            cmdParse.TabIndex = 1;
            cmdParse.Text = "Process Outstanding Combat Logs";
            cmdParse.UseVisualStyleBackColor = true;
            cmdParse.Click += cmdParse_Click;
            // 
            // grpGW2Configurations
            // 
            grpGW2Configurations.Controls.Add(cmdSaveUploadToken);
            grpGW2Configurations.Controls.Add(lblUploadToken);
            grpGW2Configurations.Controls.Add(label3);
            grpGW2Configurations.Location = new Point(12, 93);
            grpGW2Configurations.Name = "grpGW2Configurations";
            grpGW2Configurations.Size = new Size(671, 55);
            grpGW2Configurations.TabIndex = 9;
            grpGW2Configurations.TabStop = false;
            grpGW2Configurations.Text = "Configurations";
            // 
            // cmdSaveUploadToken
            // 
            cmdSaveUploadToken.Location = new Point(636, 18);
            cmdSaveUploadToken.Name = "cmdSaveUploadToken";
            cmdSaveUploadToken.Size = new Size(29, 23);
            cmdSaveUploadToken.TabIndex = 4;
            cmdSaveUploadToken.Text = "...";
            cmdSaveUploadToken.UseVisualStyleBackColor = true;
            cmdSaveUploadToken.Click += cmdSaveUploadToken_Click;
            // 
            // lblUploadToken
            // 
            lblUploadToken.BackColor = SystemColors.Window;
            lblUploadToken.BorderStyle = BorderStyle.FixedSingle;
            lblUploadToken.Location = new Point(106, 19);
            lblUploadToken.Name = "lblUploadToken";
            lblUploadToken.Size = new Size(524, 20);
            lblUploadToken.TabIndex = 3;
            lblUploadToken.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 22);
            label3.Name = "label3";
            label3.Size = new Size(83, 15);
            label3.TabIndex = 2;
            label3.Text = "Upload Token:";
            // 
            // combatLogProcessTimer
            // 
            combatLogProcessTimer.Enabled = true;
            combatLogProcessTimer.Interval = 30000;
            combatLogProcessTimer.Tick += combatLogProcessTimer_Tick;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(12, 355);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(81, 15);
            lblVersion.TabIndex = 5;
            lblVersion.Text = "Version 0.0.0.0";
            // 
            // lblVersionMessage
            // 
            lblVersionMessage.AutoSize = true;
            lblVersionMessage.Location = new Point(118, 355);
            lblVersionMessage.Name = "lblVersionMessage";
            lblVersionMessage.Size = new Size(110, 15);
            lblVersionMessage.TabIndex = 10;
            lblVersionMessage.Text = "<version message>";
            // 
            // cmdUpdateApplication
            // 
            cmdUpdateApplication.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmdUpdateApplication.ForeColor = Color.DarkGreen;
            cmdUpdateApplication.Location = new Point(364, 351);
            cmdUpdateApplication.Name = "cmdUpdateApplication";
            cmdUpdateApplication.Size = new Size(75, 23);
            cmdUpdateApplication.TabIndex = 11;
            cmdUpdateApplication.Text = "Update!";
            cmdUpdateApplication.UseVisualStyleBackColor = true;
            cmdUpdateApplication.Visible = false;
            cmdUpdateApplication.Click += cmdUpdateApplication_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(699, 386);
            Controls.Add(cmdUpdateApplication);
            Controls.Add(lblVersionMessage);
            Controls.Add(lblVersion);
            Controls.Add(grpGW2Configurations);
            Controls.Add(grpProcessingInformation);
            Controls.Add(cmdParse);
            Controls.Add(grpHygienAndPreferences);
            Controls.Add(grpArcDPS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GW2 WvW Attendance Uploader";
            FormClosing += frmMain_FormClosing;
            Shown += frmMain_Shown;
            grpArcDPS.ResumeLayout(false);
            grpArcDPS.PerformLayout();
            grpHygienAndPreferences.ResumeLayout(false);
            grpHygienAndPreferences.PerformLayout();
            grpProcessingInformation.ResumeLayout(false);
            grpProcessingInformation.PerformLayout();
            grpGW2Configurations.ResumeLayout(false);
            grpGW2Configurations.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpArcDPS;
        private Button cmdModifyCombatFolder;
        private Label lblCombatLogFolder;
        private Label label2;
        private GroupBox grpHygienAndPreferences;
        private CheckBox chkShowInTaskbar;
        private CheckBox chkAutoStartApp;
        private CheckBox chkProcessFilesOnStartup;
        private GroupBox grpProcessingInformation;
        private Label lblTotalCombatLogsProcessed;
        private Label lblCombatLogsToParse;
        private Button cmdParse;
        private Label label8;
        private Label label4;
        private GroupBox grpGW2Configurations;
        private Label lblUploadToken;
        private Label label3;
        private Button cmdSaveUploadToken;
        private CheckBox chkStartMinimized;
        private Label lblCombatFileErrors;
        private System.Windows.Forms.Timer combatLogProcessTimer;
        private Label lblVersion;
        private Label lblVersionMessage;
        private Button cmdUpdateApplication;
    }
}
