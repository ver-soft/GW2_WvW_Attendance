
namespace GW2_WvW_Attendance_Uploader
{
    public partial class frmMain : Form
    {
        #region Handles for single instance of the application
        private readonly EventWaitHandle _showEvent;
        private RegisteredWaitHandle? _registeredWait;

        #endregion

        #region Form level variables

        private bool _isLoading = false;
        private bool _timerProtector = false;
        private bool _autoProcessFiles = false;

        private NotifyIcon? _trayIcon;
        private ContextMenuStrip? _trayMenu;
        private bool _hasShownTrayTip = false;
        private Icon? _appIcon;

        #endregion

        public frmMain(frmLoading splashScreen)
        {
            using (var ms = new MemoryStream(Properties.Resources.image_3c0f7cf4))
            {
                _appIcon = new Icon(ms);
            }
            // Ensure the main window stays hidden from the OS during creation
            this.Visible = false;
            _isLoading = true;

            InitializeComponent();

            #region Listener activation

            _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, Program.ShowEventName);

            // Listen for activation signals from secondary instances without blocking a thread
            _registeredWait = ThreadPool.RegisterWaitForSingleObject(
                _showEvent,
                (state, timedOut) =>
                {
                    if (!IsDisposed && IsHandleCreated)
                    {
                        BeginInvoke(RestoreAndFocus);
                    }
                },
                null,
                Timeout.Infinite,
                executeOnlyOnce: false);

            #endregion

            InitializeTrayIcon();

            splashScreen.TopMost = true;
            this.Icon = _appIcon;

            #region Setup the configuration

            splashScreen.UpdateStatus("Loading settings...");
            _ = Logger.Log("[INITIALIZATION] Loading settings...");

            var (loadConfigSuccess, loadConfigError) = Configuration.LoadConfiguration();

            UploadToken.Token = Configuration.UploadToken;

            lblUploadToken.Text = Configuration.UploadToken;
            lblCombatLogFolder.Text = Configuration.ArcDPSCombatLogFilePath;
            chkAutoStartApp.Checked = Configuration.AutoRunOnStartup;
            chkStartMinimized.Checked = Configuration.StartApplicationMinimized;
            chkShowInTaskbar.Checked = Configuration.ShowInTaskbar;
            chkProcessFilesOnStartup.Checked = Configuration.AutoProcessLogs;

            // This may be the very first load
            // If it is, the ArcDPS directory will be blank, so, use the path detector to locate it if we can
            if (Configuration.ArcDPSCombatLogFilePath == "")
            {
                // If it cannot locate it through the logic, it will default to what would be ArcDPS default install
                string detectedPath = CombatParsing.ArcDpsPathDetector.DetectCombatLogDirectory();
                // update the configuration with the arc path and set the label
                Configuration.UpdateConfiguration(theArcDPSPath: detectedPath);
                lblCombatLogFolder.Text = Configuration.ArcDPSCombatLogFilePath;
                _ = Logger.Log($"[INITIALIZATION] Using auto detected ArcDPS path: {detectedPath}...");
            }

            // Now validate upload token
            if (string.IsNullOrWhiteSpace(lblUploadToken.Text))
            {
                // Light red/pink is usually easier to read than pure Color.Red
                lblUploadToken.BackColor = Color.MistyRose; // otherwise Window
                _ = Logger.Log("[INITIALIZATION] Missing upload token...");
            }

            // If the combat directory does not exist, make it light pink so it gets fixed
            if (!Directory.Exists(Configuration.ArcDPSCombatLogFilePath))
            {
                lblCombatLogFolder.BackColor = Color.MistyRose;
                _ = Logger.Log($"[INITIALIZATION] ArcDPS path not found: {Configuration.ArcDPSCombatLogFilePath}...");
            }

            // react to the settings and make the app run accordingly
            // Validate the auto start setting and update the registry if needed
            var (isInStartup, isInStartupError) = Helpers.HelperFunctions.IsApplicationInStartup();
            if (isInStartup != Configuration.AutoRunOnStartup)
            {
                _ = Logger.Log("[WARNING] Autostart settings differ from registry. Attempting to update...");
                // Attempt to update the registry for auto start
                var (isSuccess, errorString) = Helpers.HelperFunctions.AddApplicationToStartup(Configuration.AutoRunOnStartup);
                if (!isSuccess)
                {
                    // Old values will remain
                    _ = Logger.Log($"[ERROR]Failed to synchronize auto start settings: {errorString}");
                }
            }

            // Minimize if the user requested it.
            if (Configuration.StartApplicationMinimized)
            {
                this.WindowState = FormWindowState.Minimized;
            }
            _ = Logger.Log($"[INITIALIZATION] Application started minimized: {Configuration.StartApplicationMinimized}...");

            // Show in taskbar or not depending on the user setting
            this.ShowInTaskbar = Configuration.ShowInTaskbar;
            _ = Logger.Log($"[INITIALIZATION] Application showing in taskbar: {Configuration.ShowInTaskbar}...");

            splashScreen.UpdateStatus("Checking for logs...");
            updateCombatLogInformation("[INITIALIZATION");

            // If we are autoprocessing files, start the file watcher, then, trigger the processing of any outstanding files
            // the timer tick will automatically pick up the files
            _autoProcessFiles = Configuration.AutoProcessLogs;

            #endregion

            // Close the splash screen after the main form is loaded
            splashScreen.Close();

            _isLoading = false;
        }

        #region Tray Icon

        private void InitializeTrayIcon()
        {
            // Create a right-click menu
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add("Open", null, OnOpen);
            _trayMenu.Items.Add("Quit", null, OnExit);

            // Initialize the tray icon
            _trayIcon = new NotifyIcon
            {
                Text = "GW2 WvW Attendance Uploader",
                Icon = _appIcon,
                ContextMenuStrip = _trayMenu,
                Visible = true
            };

            // Restore window on double-click
            _trayIcon.DoubleClick += OnOpen;
        }

        private void OnOpen(object? sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private void OnExit(object? sender, EventArgs e)
        {
            _trayIcon?.Visible = false; // Clean up the icon before exiting
            _trayIcon?.Dispose();
            Application.Exit();
        }

        #endregion

        #region Single Instance Handlers
        private void RestoreAndFocus()
        {
            // Unhide if minimized to the system tray
            if (!Visible)
            {
                Show();
            }

            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }

            // Bring to front and give keyboard focus
            Activate();
        }
        #endregion

        #region Button Click Handlers

        // ==========================================
        // Button click handler to set the upload token
        // ==========================================
        private void cmdSaveUploadToken_Click(object sender, EventArgs e)
        {
            if (_isLoading) { return; } // don't do any updates if loading

            _timerProtector = true; // Don't let the timer tick while we are updating anything

            // Show the upload token dialog for the user to enter
            frmChangeUploadToken frmChangeUploadToken = new frmChangeUploadToken();
            // Prepopulate the existing token
            frmChangeUploadToken.SetUploadToken(Configuration.UploadToken);
            // Show the form
            DialogResult result = frmChangeUploadToken.ShowDialog(this);

            // Check the result. If OK, save the token
            if (result == DialogResult.OK)
            {
                var (isSuccess, errorString) = Configuration.UpdateConfiguration(theUploadToken: frmChangeUploadToken.GetUploadToken());

                if (isSuccess)
                {
                    // update the configuration label on the main form
                    this.lblUploadToken.Text = Configuration.UploadToken;
                    if (!string.IsNullOrWhiteSpace(lblUploadToken.Text)) // it is a value. We won't necessarily validate it here.. just non empty
                    {
                        // Make the window a normal color
                        lblUploadToken.BackColor = SystemColors.Window;
                        _ = Logger.Log("[INFO] Upload token was updated...");
                    }
                }
                else
                {
                    // Old values will stay put due to failure to update
                    MessageBox.Show($"Failed to update upload token: {errorString}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            _timerProtector = false; // let the timer do its thing again
        }

        private void cmdModifyCombatFolder_Click(object sender, EventArgs e)
        {
            if (_isLoading) { return; } // don't do any updates if loading

            _timerProtector = true; // Don't let the timer tick while we are updating anything

            // Show the ArcDPS combat log folder dialog for the user to enter
            using (var folderDialog = new FolderBrowserDialog())
            {
                // Optional configuration
                folderDialog.Description = "Select the directory containing your logs";
                folderDialog.UseDescriptionForTitle = true; // Shows description as title on newer Windows versions
                folderDialog.ShowNewFolderButton = true;
                folderDialog.InitialDirectory = lblCombatLogFolder.Text;

                // Check if they selected ok
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    // Attempt to save the configuration
                    var (isSuccess, errorString) = Configuration.UpdateConfiguration(theArcDPSPath: folderDialog.SelectedPath);

                    // Saving the config file was successful so go ahead and update the UI and directory monitoring if needed
                    if (isSuccess)
                    {
                        // Update the new data
                        lblCombatLogFolder.Text = folderDialog.SelectedPath;
                        lblCombatLogFolder.BackColor = SystemColors.Window;
                        SetMessageLabelText("", Color.MistyRose);
                        _ = Logger.Log("[INFO] Combat log folder was updated...");

                        // update the log file information
                        updateCombatLogInformation("[COMBAT FOLDER CHANGE]");
                    }
                    else
                    {
                        // Old values will remain
                        MessageBox.Show($"Failed to update ArcDPS folder: {errorString}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            _timerProtector = false; // let the timer do its thing again
        }

        private void cmdParse_Click(object sender, EventArgs e)
        {
            // forward to the function to do the work
            DoParseFiles();
        }

        private async void DoParseFiles()
        {
            try
            {
                _timerProtector = true; // Don't let the timer tick while we are updating anything

                // Don't allow changing of items that could impact processing
                chkProcessFilesOnStartup.Enabled = false;

                _trayMenu?.Items[1].Enabled = false;

                cmdParse.Enabled = false;
                cmdModifyCombatFolder.Enabled = false;
                cmdSaveUploadToken.Enabled = false;
                cmdParse.Text = "Processing ...";

                Helpers.DoParseLogs logParser = new Helpers.DoParseLogs();
                
                var parseLogsResponse = await Task.Run(() => logParser.ParseAndUploadSequentialAsync());

                ///////////////////////////////////////////////
                /// deal with the response here
                ///////////////////////////////////////////////
                switch (parseLogsResponse.Status)
                {
                    case Helpers.ParseLogsResponse.StatusCode.Failed:
                        SetMessageLabelText($"Uploader encountered a failure on upload.{Environment.NewLine}Please check the logs for more information...", Color.Red);
                        break;
                    case Helpers.ParseLogsResponse.StatusCode.PartialSuccess:
                        SetMessageLabelText("Uploader encountered a partial failure...", Color.Red);
                        break;
                    case Helpers.ParseLogsResponse.StatusCode.Failed_ArcDPSPath:
                        SetMessageLabelText("Invalid ArcDPS Path...", Color.Red);
                        lblCombatLogFolder.BackColor = Color.MistyRose;
                        break;
                    case Helpers.ParseLogsResponse.StatusCode.Failed_BadToken:
                        SetMessageLabelText("Invalid Upload Token...", Color.Red);
                        lblUploadToken.BackColor = Color.MistyRose;
                        break;
                    case Helpers.ParseLogsResponse.StatusCode.Failed_CombatLogRetrieval:
                        SetMessageLabelText("Uploader encountered an issue retrieving combat logs.{Environment.NewLine}Please check the logs for more information....", Color.Red);
                        break;
                    case Helpers.ParseLogsResponse.StatusCode.Failed_NoLogs:
                        SetMessageLabelText("Uploader found no logs to process....", this.label2.ForeColor);
                        break;
                    case Helpers.ParseLogsResponse.StatusCode.Success:
                        SetMessageLabelText($"Uploaded Successfully: {DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")}", this.label2.ForeColor);

                        break;
                }
            }
            finally
            {
                // Reallow changing
                cmdParse.Text = "Process Outstanding Combat Logs";
                cmdParse.Enabled = true;
                cmdModifyCombatFolder.Enabled = true;
                cmdSaveUploadToken.Enabled = true;

                updateCombatLogInformation("[PARSER]");

                _trayMenu?.Items[1].Enabled = true;

                chkProcessFilesOnStartup.Enabled = true;

                _timerProtector = false; // let the timer do its thing again
            }
        }

        #endregion

        #region Checkbox Handlers
        // ==========================================
        // Check Box Handler for setting auto start on windows or not
        // ==========================================
        private void chkAutoStartApp_CheckedChanged(object sender, EventArgs e)
        {
            if (_isLoading) { return; } // don't do any updates if loading
            bool isSuccess = false;
            string messageString = string.Empty;

            // Check value changed so save the update
            (isSuccess, messageString) = Configuration.UpdateConfiguration(doAutoRunOnStartup: chkAutoStartApp.Checked);

            if (isSuccess)
            {
                // Attempt to update the registry for auto start
                (isSuccess, messageString) = Helpers.HelperFunctions.AddApplicationToStartup(chkAutoStartApp.Checked);
                if (isSuccess)
                {
                    _ = Logger.Log($"[INFO] Auto start settings updated successfully to: {chkAutoStartApp.Checked}");
                }
            }

            // if things failed, show the error to the user
            if (!isSuccess)
            {
                _ = Logger.Log($"[INFO] Failed to update auto start settings: {messageString}");
                // Old values will remain
                MessageBox.Show($"Failed to update auto start settings: {messageString}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Revert the checkbox to the previous value
                _isLoading = true; // prevent the event from firing again
                chkAutoStartApp.Checked = !chkAutoStartApp.Checked;
                _isLoading = false; // allow events to fire again
            }
        }

        // ==========================================
        // Check Box Handler for telling the app to start minimized or not
        // ==========================================
        private void chkStartMinimized_CheckedChanged(object sender, EventArgs e)
        {
            if (_isLoading) { return; } // don't do any updates if loading

            bool isSuccess = false;
            string messageString = string.Empty;

            // Check value changed so save the update
            (isSuccess, messageString) = Configuration.UpdateConfiguration(doStartApplicationMinimized: chkStartMinimized.Checked);
            if (isSuccess)
            {
                _ = Logger.Log($"[INFO] Start minimized settings updated successfully to: {chkStartMinimized.Checked}");
            }
            else
            {
                _ = Logger.Log($"[INFO] Failed to update start minimized settings: {messageString}");
                // Old values will remain
                MessageBox.Show($"Failed to update start minimized settings: {messageString}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Revert the checkbox to the previous value
                _isLoading = true; // prevent the event from firing again
                chkStartMinimized.Checked = !chkStartMinimized.Checked;
                _isLoading = false; // allow events to fire again
            }
        }

        // ==========================================
        // Check Box Handler for showing the app in the taskbar or not
        // ==========================================
        private void chkShowInTaskbar_CheckedChanged(object sender, EventArgs e)
        {
            if (_isLoading) { return; } // don't do any updates if loading

            bool isSuccess = false;
            string messageString = string.Empty;

            // Check value changed so save the update
            (isSuccess, messageString) = Configuration.UpdateConfiguration(doShowInTaskbar: chkShowInTaskbar.Checked);

            if (isSuccess)
            {
                // Show in taskbar or not depending on the user setting
                this.ShowInTaskbar = Configuration.ShowInTaskbar;
                _ = Logger.Log($"[INFO] Show in taskbar settings updated successfully to: {chkShowInTaskbar.Checked}");
            }

            // if things failed, show the error to the user
            if (!isSuccess)
            {
                _ = Logger.Log($"[INFO] Failed to update show in taskbar settings: {messageString}");
                // Old values will remain
                MessageBox.Show($"Failed to update show in taskbar settings: {messageString}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Revert the checkbox to the previous value
                _isLoading = true; // prevent the event from firing again
                chkShowInTaskbar.Checked = !chkShowInTaskbar.Checked;
                _isLoading = false; // allow events to fire again
            }
        }

        // ==========================================
        // Check Box Handler for telling the app to process files on startup or not
        // ==========================================
        private void chkProcessFilesOnStartup_CheckedChanged(object sender, EventArgs e)
        {
            if (_isLoading) { return; } // don't do any updates if loading

            // Check value changed so save the update
            var (isSuccess, errorString) = Configuration.UpdateConfiguration(doAutoProcessLogs: chkProcessFilesOnStartup.Checked);

            // if the save was successful
            if (isSuccess)
            {
                // set the flag to auto process based on the check state
                _autoProcessFiles = chkProcessFilesOnStartup.Checked;

                _ = Logger.Log($"[INFO] Process files on startup changed to: {chkProcessFilesOnStartup.Checked}");
            }

            // if things failed, show the error to the user
            if (!isSuccess)
            {
                // Old values will remain
                MessageBox.Show($"Failed to update auto process settings: {errorString}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Revert the checkbox to the previous value
                _isLoading = true; // prevent the event from firing again
                chkProcessFilesOnStartup.Checked = !chkProcessFilesOnStartup.Checked;
                _isLoading = false; // allow events to fire again
            }
        }

        #endregion

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Don't actually close the app but rather send it to the system tray.
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();

                // Show the notification bubble the first time it hides to the tray
                if (!_hasShownTrayTip)
                {
                    _trayIcon?.ShowBalloonTip(
                        3000, // Duration in milliseconds (note: Windows 10/11 overrides this with system notification duration)
                        "Still Running",
                        "The application is running in the system tray. Double-click the icon to reopen.",
                        ToolTipIcon.Info
                    );
                    _hasShownTrayTip = true;
                }
            }
            else
            {
                // ApplicationExitCall (from tray) or WindowsShutDown -> allow close and clean up
                _autoProcessFiles = false;

                _trayIcon?.Visible = false;
                _trayIcon?.Dispose();
                // Unregister
                _registeredWait?.Unregister(_showEvent);
                _showEvent.Dispose();
            }
        }

        private void combatLogProcessTimer_Tick(object sender, EventArgs e)
        { 
            // we don't want the timer tick to activate anything while we are in the midst of processing any logs
            if (_timerProtector == false && _autoProcessFiles == true)
            {
                DoParseFiles(); // Do Parse protects us so we don't need to
            }

            // update the screen with new stats
            updateCombatLogInformation("[TIMER TICK]");
        }

        private void updateCombatLogInformation(string logStage)
        {
            var (success, processedLogs, unprocessedLogs, message) = CombatLogFilesHelper.RetrieveCombatLogInformation();
            if (!success)
            {
                _ = Logger.Log($"{logStage} FAILURE: Failed to retrieve combat log information: {message}...");
                SetMessageLabelText($"There was an issue retrieving combat log information.{Environment.NewLine} {message}...", Color.MistyRose);
                

                if (message != null && message.StartsWith("ArcDPS folder not found."))
                {
                    lblCombatLogFolder.BackColor = Color.MistyRose;
                }
            }
            else
            {
                //SetMessageLabelText("", Color.MistyRose);
                //lblCombatLogFolder.BackColor = SystemColors.Window;
                this.lblTotalCombatLogsProcessed.Text = processedLogs.ToString();
                this.lblCombatLogsToParse.Text = unprocessedLogs?.Count().ToString();

                _ = Logger.Log($"{logStage} Combat log information. Processed: {processedLogs}...    Unprocessed: {unprocessedLogs?.Count()}...");
            }
        }

        private void SetMessageLabelText(string text, Color fontColor)
        {
            this.lblCombatFileErrors.Text = text;
            this.lblCombatFileErrors.ForeColor = fontColor;
        }
    }
}
