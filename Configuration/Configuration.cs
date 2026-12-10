using System.Text;

namespace GW2_WvW_Attendance_Uploader
{
    public static class Configuration
    {
        #region User Configurable Settings

        #region Upload Token Configuration
        public static string UploadToken { get; set; } = "";
        public static bool TokenInvalid { get; set; } = false;

        #endregion

        #region Combat Log Configuration
        public static string ArcDPSCombatLogFilePath { get; set; } = "";//$"{Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)}\\Guild Wars 2\\addons\\arcdps\\arcdps.cbtlogs";
        public static string WvWSubDirectory { get; } = "\\WvW (1)";
        
        #endregion

        #region Hygiene And Preferences Configuration
        public static bool AutoRunOnStartup { get; set; } = false;
        public static bool StartApplicationMinimized { get; set; } = false;
        public static bool ShowInTaskbar { get; set; } = true;
        public static bool AutoProcessLogs { get; set; } = false;
        #endregion

        #endregion

        #region Logging Configuration
        public static string LogFilePath { get; } = ".\\logs\\";
        public static string LogFileName { get; } = $"{LogFilePath}GW2_WvW_Attendance_Uploader_{DateTime.Now:yyyy-MM-dd}.log";
        public static int MaxLogFiles { get; } = 15; // Maximum number of log files to keep

        // we will create 0 length files to indicate what file got parsed so we can skip next time we run the parser
        public static string ParsedCombatLogsFilePath { get; } = ".\\parsed_logs\\";
        public static string ParsedCombatLogsExtensionAddon { get; } = ".parsed";

        #endregion

        #region Configuration File
        public static string ConfigurationFilePath { get; } = ".\\configuration\\";
        public static string ConfigurationFileName { get; } = "GW2_WvW_Attendance_Uploader.config";
        #endregion

        public static string AppVersion { get; set; } = "";
        public static string LatestVersion { get; set; } = "";
       

        #region Read / Write Functions
        /// <summary>
        /// Performs the update and write of the changes sent in for the configuration file
        /// </summary>
        /// <param name="theUploadToken"></param>
        /// <param name="theArcDPSPath"></param>
        /// <param name="doAutoRunOnStartup"></param>
        /// <param name="doStartApplicationMinimized"></param>
        /// <param name="doShowInTaskbar"></param>
        /// <param name="doAutoProcessLogs"></param>
        /// <returns></returns>
        public static (bool, string) UpdateConfiguration(string? theUploadToken = null, 
                                                         string? theArcDPSPath = null, 
                                                         bool? doAutoRunOnStartup = null, 
                                                         bool? doStartApplicationMinimized = null, 
                                                         bool? doShowInTaskbar = null, 
                                                         bool? doAutoProcessLogs = null)
        {
            bool success = true;
            string errorMessage = string.Empty;

            string uploadToken = theUploadToken ?? Configuration.UploadToken;
            string arcDPSPath = theArcDPSPath ?? Configuration.ArcDPSCombatLogFilePath;
            bool autoRunOnStartup = doAutoRunOnStartup ?? Configuration.AutoRunOnStartup;
            bool startApplicationMinimized = doStartApplicationMinimized ?? Configuration.StartApplicationMinimized;
            bool showInTaskbar = doShowInTaskbar ?? Configuration.ShowInTaskbar;
            bool autoProcess = doAutoProcessLogs ?? Configuration.AutoProcessLogs;

            try
            {
                // This could be the first save so ensure the configuration directory exists
                if (!Directory.Exists(Configuration.ConfigurationFilePath))
                {
                    Directory.CreateDirectory(Configuration.ConfigurationFilePath);
                    _ = Logger.Log("[INFO] Created configuration directory...");
                }

                // Create the configuration file content
                StringBuilder configFileContent = new StringBuilder();
                configFileContent.AppendLine("////////////////////////////////////////////////////");
                configFileContent.AppendLine("// Upload Token");
                configFileContent.AppendLine("////////////////////////////////////////////////////");
                configFileContent.AppendLine($"UploadToken={uploadToken}");
                configFileContent.AppendLine();

                configFileContent.AppendLine("////////////////////////////////////////////////////");
                configFileContent.AppendLine("// ArcDPS Path");
                configFileContent.AppendLine("////////////////////////////////////////////////////");
                configFileContent.AppendLine($"ArcDPSPath={arcDPSPath}");
                configFileContent.AppendLine();

                configFileContent.AppendLine("////////////////////////////////////////////////////");
                configFileContent.AppendLine("// User Preferences");
                configFileContent.AppendLine("////////////////////////////////////////////////////");
                configFileContent.AppendLine($"AutoRunOnStartup={autoRunOnStartup}");
                configFileContent.AppendLine($"StartApplicationMinimized={startApplicationMinimized}");
                configFileContent.AppendLine($"ShowInTaskbar={showInTaskbar}");
                configFileContent.AppendLine($"AutoProcessLogs={autoProcess}");
                configFileContent.AppendLine();

                // Write the configuration file
                File.WriteAllText($"{Configuration.ConfigurationFilePath}{Configuration.ConfigurationFileName}", configFileContent.ToString());

                // Set the new values now they are updated in the file
                UploadToken = uploadToken;
                ArcDPSCombatLogFilePath = arcDPSPath;
                AutoRunOnStartup = autoRunOnStartup;
                ShowInTaskbar = showInTaskbar;
                AutoProcessLogs = autoRunOnStartup;
                StartApplicationMinimized = startApplicationMinimized;

                _ = Logger.Log("[INFO] Configuration saved successfully...");
            }
            catch (Exception ex)
            {
                success = false;
                errorMessage = $"Error saving configuration: {ex.Message}";
                // Log the error
                _ = Logger.Log($"[ERROR] Error saving configuration: {ex.Message}");
            }

            return (success, errorMessage);
        }

        /// <summary>
        /// Loads the configuration file data. if it does not load, it will just use defaults
        /// </summary>
        /// <returns></returns>
        public static (bool, string) LoadConfiguration()
        {
            // If no configuration file exists, then simply use the default values and return
            if(!File.Exists($"{Configuration.ConfigurationFilePath}{Configuration.ConfigurationFileName}"))
            {
                _ = Logger.Log("[INFO] Configuration using defaults...");
                return (true, string.Empty);
            }

            bool success = true;
            string errorMessage = string.Empty;

            try 
            {
                // Read the configuration file
                string[] configFileLines = File.ReadAllLines($"{Configuration.ConfigurationFilePath}{Configuration.ConfigurationFileName}");

                // Iterate the configuration file lines and parse the key-value pairs
                foreach (string line in configFileLines)
                {
                    // Skip comments and empty lines
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//"))
                    {
                        continue;
                    }
                    // Split the line into key and value
                    string[] keyValue = line.Split('=');
                    if (keyValue.Length != 2)
                    {
                        _ = Logger.Log($"[WARNING] Invalid configuration line: {line}");
                        continue;
                    }
                    string key = keyValue[0].Trim();
                    string value = keyValue[1].Trim();
                    // Set the configuration values based on the keys
                    switch (key)
                    {
                        case "UploadToken":
                            Configuration.UploadToken = value;
                            break;
                        case "ArcDPSPath":
                            Configuration.ArcDPSCombatLogFilePath = value;
                            break;
                        case "AutoRunOnStartup":
                            Configuration.AutoRunOnStartup = bool.TryParse(value, out bool autoRun) && autoRun;
                            break;
                        case "StartApplicationMinimized":
                            Configuration.StartApplicationMinimized = bool.TryParse(value, out bool startMinimized) && startMinimized;
                            break;
                        case "ShowInTaskbar":
                            Configuration.ShowInTaskbar = bool.TryParse(value, out bool showInTaskbar) && showInTaskbar;
                            break;
                        case "AutoProcessLogs":
                            Configuration.AutoProcessLogs = bool.TryParse(value, out bool autoProcess) && autoProcess;
                            break;
                        default:
                            _ = Logger.Log($"[WARNING] Unknown configuration key: {key}");
                            break;
                    }
                }

                _ = Logger.Log("[INFO] Configuration loaded successfully...");
            }
            catch ( Exception ex )
            {
                success = false;
                errorMessage = $"Error loading configuration: {ex.Message}";
                // Log the error
                _ = Logger.Log($"[ERROR] Error loading configuration: {ex.Message}");
            }

            return (success, errorMessage);
        }
        #endregion
    }
}
