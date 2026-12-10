
using GW2_WvW_Attendance_Uploader.Exceptions;
using System.Diagnostics;
using System.Reflection;
using System.IO.Compression;
using System.Reflection.Emit;
using static GW2_WvW_Attendance_Uploader.UploadToken;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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
        private System.Windows.Forms.ToolTip _toolTip;
        private bool _hasShownTrayTip = false;
        private Icon? _appIcon;

        private frmLoading _splashScreen;

        #endregion

        public frmMain(frmLoading splashScreen)
        {
            // store a reference to the splashScreen object so we can close it later (not in this constructor)
            _splashScreen = splashScreen;

            InitializeComponent();

            // Grab our icon
            using (var ms = new MemoryStream(Properties.Resources.image_3c0f7cf4))
            {
                _appIcon = new Icon(ms);
            }
            // Ensure the main window stays hidden from the OS during creation
            this.Visible = false;
            _isLoading = true;

            // Get the CURRENT version of the app that is running
            Version? version = Assembly.GetExecutingAssembly().GetName().Version;
            string theVersion = version != null ? version.ToString(3) : "0.0.0";
            Configuration.AppVersion = theVersion;
            lblVersion.Text = $"Version: {Configuration.AppVersion}";
            lblVersionMessage.Text = "";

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

            _toolTip = new System.Windows.Forms.ToolTip();
            _toolTip.AutoPopDelay = 5000; // How long it stays visible (ms)
            _toolTip.InitialDelay = 500;  // Delay before appearing (ms)
            _toolTip.ReshowDelay = 200;   // Delay between subsequent tooltips
            _toolTip.ShowAlways = true;   // Show even if the form isn't active

            // Attach the hover text to your label
            _toolTip.SetToolTip(this.lblCombatFileErrors, this.lblCombatFileErrors.Text);


            _splashScreen.TopMost = true;

            #region Setup the configuration

            _splashScreen.UpdateStatus("Loading settings...");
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
                string detectedPath = Helpers.ArcDpsPathDetector.DetectCombatLogDirectory();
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

            Logger.CleanupOldLogs(10);

            _splashScreen.UpdateStatus("Checking for logs...");
            // This function does the retrieve and setting of the values in one shot
            SetCombatLabelText();

            // If we are autoprocessing files, start the file watcher, then, trigger the processing of any outstanding files
            // the timer tick will automatically pick up the files
            _autoProcessFiles = Configuration.AutoProcessLogs;

            #endregion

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
                        SetMessageLabelText("", SystemColors.Window);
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
                        SetCombatLabelText();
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
                cmdUpdateApplication.Enabled = false;
                cmdModifyCombatFolder.Enabled = false;
                cmdSaveUploadToken.Enabled = false;
                cmdParse.Text = "Processing ...";


                // Initate the log parser
                Helpers.DoParseLogs logParser = new Helpers.DoParseLogs();

                // Call the parser
                // This will either:
                //   1) return the status of success
                //   -  throw ArcDPSFolderNotFoundException
                //   -  thrwo CombatLogRetrievalException
                //   -  throw NoCombatLogsToParseException
                //   -  throw MissingSupabaseUploadTokenException
                //   -  throw InvalidSupabaseUploadTokenException
                //   -  throw SupabaseUploadException
                //   -  throw general exception

                var parseLogsResponse = await Task.Run(() => logParser.ParseAndUploadSequentialAsync());

                // didn't throw so must have succeeded
                switch (parseLogsResponse.Status)
                {
                    // Failed should be from the upload failure so double check that (or failure altogether)

                    //case Helpers.ParseLogsResponse.StatusCode.Failed:
                    //    SetMessageLabelText($"Uploader encountered a failure on upload.{Environment.NewLine}Please check the logs for more information...", Color.Red);
                    //    break;
                    case Helpers.ParseLogsResponse.StatusCode.PartialSuccess:
                        SetMessageLabelText("Uploader encountered a partial failure...", Color.Red);
                        break;
                    case Helpers.ParseLogsResponse.StatusCode.Success:
                        SetMessageLabelText($"Uploaded Successfully: {DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")}", this.label2.ForeColor);

                        break;
                }
            }
            catch (Exceptions.ArcDPSFolderNotFoundException arcEx)
            {
                SetMessageLabelText(arcEx.Message, Color.Red);
                lblCombatLogFolder.BackColor = Color.MistyRose;
            }
            catch (Exceptions.CombatLogRetrievalException clEx)
            {
                SetMessageLabelText(clEx.Message, Color.Red);
            }
            catch (Exceptions.InvalidSupabaseUploadTokenException itEx)
            {
                SetMessageLabelText(itEx.Message, Color.Red);
                lblUploadToken.BackColor = Color.MistyRose;
            }
            catch (Exceptions.MissingSupabaseUploadTokenException mtEx)
            {
                SetMessageLabelText(mtEx.Message, Color.Red);
                lblUploadToken.BackColor = Color.MistyRose;
            }
            catch (Exceptions.NoCombatLogsToParseException nclEx)
            {
                SetMessageLabelText(nclEx.Message, SystemColors.ControlText);
            }
            catch (Exceptions.ParserException pEx)
            {
                SetMessageLabelText(pEx.Message, Color.Red);
            }
            catch (Exceptions.SupabaseUploadException suEx)
            {
                string message = "";
                if (suEx.TotalSuccessfulCallsToDatabase > 0) { message = $"Partial success. {suEx.TotalSuccessfulCallsToDatabase} calls to database succeeded.{Environment.NewLine}"; }
                SetMessageLabelText($"{message}{suEx.Message}", Color.Red);

                _ = Logger.Log($"[PARSER ERROR] ** End Parsing {DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")}");
                _ = Logger.Log($"            Parsed {suEx.TotalLogFilesParsed} logs in {suEx.TotalTimeSpent.TotalSeconds:F2} seconds...");
                _ = Logger.Log($"            Total attendees across all files: {suEx.TotalAttendees}...");
                _ = Logger.Log($"            Total unique attendees across all files: {suEx.TotalUniqueAttendees}...");
                _ = Logger.Log($"            Total attendees filtered due to duplicate attendance on same combat date: {suEx.TotalAttendees - suEx.TotalUniqueAttendees}");
                _ = Logger.Log($"            Total attendees stored in database: {suEx.TotalAttendeesStoredToDatabase}");
                _ = Logger.Log($"            Total attendees filtered in database due to duplicate attendance on same combat date: {suEx.TotalUniqueAttendees - suEx.TotalAttendeesStoredToDatabase}");
                _ = Logger.Log($"            Total successful calls to database: {suEx.TotalSuccessfulCallsToDatabase}");
            }
            catch (Exception ex)
            {
                SetMessageLabelText(ex.Message, Color.Red);
            }
            finally
            {
                // Re-allow changing
                cmdParse.Text = "Process Outstanding Combat Logs";
                cmdParse.Enabled = true;
                cmdUpdateApplication.Enabled = true;
                cmdModifyCombatFolder.Enabled = true;
                cmdSaveUploadToken.Enabled = true;

                SetCombatLabelText();

                _trayMenu?.Items[1].Enabled = true;

                chkProcessFilesOnStartup.Enabled = true;

                _timerProtector = false; // let the timer do its thing again
            }
        }

        /// <summary>
        /// Update application click handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void cmdUpdateApplication_Click(object sender, EventArgs e)
        {
            this.combatLogProcessTimer.Enabled = false;

            // utilize the splash screen here??
            frmLoading downloadSplash = new frmLoading();
            downloadSplash.Show(this);
            downloadSplash.UpdateStatus("Downloading zip file...");

            this.Enabled = false;
            string downloadUrl = $"https://gw2-wvw-attendance.vercel.app//GW2_WvW_Attendance_Uploader_{Configuration.LatestVersion}.zip";
            string currentExePath = Environment.ProcessPath!; // Gets the exact path of your running .exe
            string tempZipPath = Path.Combine(Path.GetTempPath(), $"GW2_WvW_Attendance_Uploader_{Configuration.LatestVersion}.zip");
            string tempExtractDir = Path.Combine(Path.GetTempPath(), "GW2_WvW_Attendance_Uploader_Update_Extracted");
            string tempExePath = Path.Combine(tempExtractDir, "GW2_WvW_Attendance_Uploader.exe"); // Exact name of your .exe inside the zip

            try
            {
                // 1. Download the .zip
                using (HttpClient client = new HttpClient())
                {
                    byte[] zipBytes = await client.GetByteArrayAsync(downloadUrl);
                    await File.WriteAllBytesAsync(tempZipPath, zipBytes);
                }

                // 2. Clean old temp folder if it exists, then extract
                if (Directory.Exists(tempExtractDir))
                    Directory.Delete(tempExtractDir, recursive: true);

                ZipFile.ExtractToDirectory(tempZipPath, tempExtractDir);

                // 3. Clean up the zip file and swap the extracted .exe
                File.Delete(tempZipPath);
                Helpers.LauncherUpdater.LaunchUpdaterAndExit(currentExePath, tempExePath);
            }
            catch (Exception ex)
            {
                // display that the update failed and re-enable everything
                MessageBox.Show($"Update failed: {ex.Message}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmdUpdateApplication.Enabled = true;
                downloadSplash.Close();
                this.Enabled = true;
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
            SetCombatLabelText();
        }

        #region Helper functions to set data on screen

        /// <summary>
        /// Sets the text and color on the error message label
        /// </summary>
        /// <param name="text"></param>
        /// <param name="fontColor"></param>
        private void SetMessageLabelText(string text, Color fontColor)
        {
            this.lblCombatFileErrors.Text = text;
            this.lblCombatFileErrors.ForeColor = fontColor;
            _toolTip.SetToolTip(this.lblCombatFileErrors, this.lblCombatFileErrors.Text);
        }
        private void SetVersionLabelText(string text, Color fontColor)
        {
            this.lblVersionMessage.Text = text;
            this.lblVersionMessage.ForeColor = fontColor;
        }



        /// <summary>
        /// Sets the counts on the labels OR the error associated with not being able to do so
        /// </summary>
        private void SetCombatLabelText()
        {
            try
            {
                // Retrieve the log data
                var (processedLogCount, outstandingLogCount, logsToProcess) = Helpers.HelperFunctions.RetrieveCombatLogData();

                // Update the labels
                this.lblCombatLogsToParse.Text = outstandingLogCount.ToString();
                this.lblTotalCombatLogsProcessed.Text = processedLogCount.ToString();
            }
            catch (Exceptions.ArcDPSFolderNotFoundException ax)
            {
                SetMessageLabelText(ax.Message, Color.MistyRose);
                // Hash out the text on the labels and let the caller manage the error text
                this.lblCombatLogsToParse.Text = "- - -";
                this.lblTotalCombatLogsProcessed.Text = "- - -";

                // Because it is specifically due to a missing folder, mark the folder as red to correct
                lblCombatLogFolder.BackColor = Color.MistyRose;

                // Log our error
                _ = Logger.Log($"[ERROR] Error updating combat log counts: {ax.Message}");
            }
            catch (Exception ex)
            {
                SetMessageLabelText(ex.Message, Color.MistyRose);

                // Hash out the text on the labels and let the caller manage the error text
                this.lblCombatLogsToParse.Text = "- - -";
                this.lblTotalCombatLogsProcessed.Text = "- - -";

                // Log our error
                _ = Logger.Log($"[ERROR] Error updating combat log counts: {ex.Message}");
            }
        }

        private void SetFormEnablement(bool enabled)
        {
            // Don't let anything happen
            this.grpArcDPS.Enabled = enabled;
            this.grpGW2Configurations.Enabled = enabled;
            this.grpHygienAndPreferences.Enabled = enabled;
            this.grpProcessingInformation.Enabled = enabled;
            this.cmdParse.Enabled = enabled;

            this.combatLogProcessTimer.Enabled = enabled;
        }

        #endregion

        /// <summary>
        /// Because we cannot await in the constructor, awaited pre validation checks are done in the shown handler
        /// We have two calls that we want to both happen so each have their own try blocks
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void frmMain_Shown(object sender, EventArgs e)
        {
            // Try to validate the token
            try
            {
                _splashScreen.UpdateStatus("Validating token...");
                var valid = await UploadToken.Validate();
            }
            catch (MissingSupabaseUploadTokenException)
            {
                // Light red/pink is usually easier to read than pure Color.Red
                lblUploadToken.BackColor = Color.MistyRose; // otherwise Window
                SetMessageLabelText("Please check your upload token...", Color.Red);
            }
            catch (InvalidSupabaseUploadTokenException)
            {
                // Light red/pink is usually easier to read than pure Color.Red
                lblUploadToken.BackColor = Color.MistyRose; // otherwise Window
                SetMessageLabelText($"Upload token marked as invalid or inactive.{Environment.NewLine}Please check your upload token...", Color.Red);
            }
            catch (Exception)
            {
                // no idea what happened.. it will get caught elsewhere
            }

            // Check the application version
            try
            {
                _splashScreen.UpdateStatus("Checking application version...");
                var versionCheckResponse = await Supabase.VersionCheck.CheckVersion(Configuration.AppVersion, "windows");
                if (versionCheckResponse != null)
                {
                    Configuration.LatestVersion = versionCheckResponse?.LatestVersion ?? "";
                    // we are forcing an update due to being too far out of date
                    if (versionCheckResponse.ForceUpdate)
                    {
                        // disable anything to process etc so they cannot proceed
                        SetFormEnablement(false);
                        SetVersionLabelText("Application out of date. Update to proceed!", Color.Red);
                        cmdUpdateApplication.Visible = true;

                    }
                    else if (versionCheckResponse.UpdateAvailable)
                    {
                        SetVersionLabelText($"Application update available: {versionCheckResponse.LatestVersion}", SystemColors.ControlText);
                        cmdUpdateApplication.Visible = true;
                    }
                }
            }
            catch (Exception)
            {
                // not critical failure, so, ignore it. If it is a real issue it will get caught later
            }
            finally
            {
                _splashScreen.Close();
                // incidate we are done loading
                _isLoading = false;

                // Activate it
                if (this.WindowState != FormWindowState.Minimized)
                {
                    this.Activate();
                }
            }
        }

    }
}
