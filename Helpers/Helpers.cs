
using Microsoft.Win32;
using System.Security.Permissions;
using static GW2_WvW_Attendance_Uploader.UploadToken;

namespace GW2_WvW_Attendance_Uploader.Helpers
{
    internal class HelperFunctions
    {
        #region Startup Management
        public static (bool, string) AddApplicationToStartup(bool addToStartup)
        {
            bool isSuccess = true;
            string returnString = string.Empty;

            try
            {
                // Set the string for logging if it is to enable or disable the setting
                string message = addToStartup ? "Auto start enabled" : "Auto start disabled";

                string appName = "GW2 WvW Attendance Uploader";
                string appPath = Application.ExecutablePath.ToString();

                // attempt to open the key for the current user to add/remove the app from startup
                using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    // If the key is not null, we can add or remove the app from startup
                    if (key != null)
                    {
                        if (addToStartup)
                        {
                            key.SetValue(appName, $"\"{appPath}\"");
                        }
                        else
                        {
                            key.DeleteValue(appName, false);
                        }

                        returnString = $"[INFO] Auto start settings were updated: {message}";
                    }
                    else // we got null so we could not add remove the entry
                    {
                        isSuccess = false;
                        returnString = "[ERROR] Unable to open registry key for auto start.";
                    }
                }
            }
            catch (Exception ex)
            {
                // handle the exception
                isSuccess = false;
                returnString = $"[ERROR] Unable to update registry: {ex.Message}";
            }

            return (isSuccess, returnString);
        }

        public static (bool, string) IsApplicationInStartup()
        {
            bool isInStartup = false;
            string returnString = string.Empty;

            try
            {
                // check if the application is in startup by looking for the registry key
                using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (key != null)
                    {
                        isInStartup = key.GetValue("GW2 WvW Attendance Uploader") != null;
                        returnString = $"[INFO] Application is set to auto start: {isInStartup}";
                    }
                    else
                    {
                        returnString = "[ERROR] Unable to open registry key for auto start.";
                    }
                }
            }
            catch (Exception ex)
            {
                returnString = $"[ERROR] Unable to check registry: {ex.Message}";
            }

            return (isInStartup, returnString);
        }

        #endregion

        #region Combat Logs

        /// <summary>
        /// Function to retrieve the counts for and returns
        ///   1) outstanding logs to be processed (count)
        ///   2) processed logs (count)
        ///   3) outstanding logs to be processed (List)
        ///   
        ///  Will raise an exception if one is encountered
        ///  - Exception
        ///  - ArcDPSFolderNotFoundException
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exceptions.ArcDPSFolderNotFoundException"></exception>
        public static (int processedLogsCount, int outstandingLogsCount, List<string>? outstandingLogsList) RetrieveCombatLogData()
        {
            int outstandingLogs = 0;
            int processedLogs = 0;
            List<string>? unparsedLogs = null;

            try
            {
                // Before we do anything, we need to ensure the parsed logs folder exists
                // to avoid an exception when no logs have been parsed yet
                if (!Directory.Exists(Configuration.ParsedCombatLogsFilePath))
                { Directory.CreateDirectory(Configuration.ParsedCombatLogsFilePath); }

                // If the combat directory does not exist, we can't proceed there either
                if (!Directory.Exists(Configuration.ArcDPSCombatLogFilePath))
                { throw new Exceptions.ArcDPSFolderNotFoundException("ArcDPS folder not found. Please select a new path."); }

                // 1. Load already-parsed filenames from your marker folder (strips ".parsed")
                HashSet<string> alreadyParsed = Directory
                    .EnumerateFiles(Configuration.ParsedCombatLogsFilePath, "*.parsed")
                    .Select(Path.GetFileNameWithoutExtension)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase)!;

                // 2. Stream source logs and keep only the ones not in the HashSet
                unparsedLogs = Directory
                    .EnumerateFiles(Configuration.ArcDPSCombatLogFilePath, "*.zevtc", SearchOption.AllDirectories)
                    .Where(fullPath => !alreadyParsed.Contains(Path.GetFileName(fullPath)))
                    .ToList();

                processedLogs = alreadyParsed.Count();
                outstandingLogs = unparsedLogs.Count();
            }
            catch (Exception ex)
            {
                _ = Logger.Log($"[ERROR] Error retrieving the list of combat log files to process: {ex.Message}");
                throw;
            }

            return (processedLogs, outstandingLogs, unparsedLogs);
        }

        /// <summary>
        /// Takes the list of logs that were parsed and calls the function to write a marker file
        /// </summary>
        /// <param name="logList"></param>
        /// <returns></returns>
        public static bool WriteProcessedLogMarkers(List<(string FilePath, FightMetadata Data)> logList)
        {
            if (logList == null || logList.Count == 0) { return true; } // nothing to do

            foreach (var log in logList)
            {
                WriteProcessedLogMarker(log.FilePath);
            }

            return true;
        }

        /// <summary>
        /// Function to write the marker file (.parsed) to the hidden parsed_logs folder
        /// </summary>
        /// <param name="processedLogFile"></param>
        /// <returns></returns>
        public static bool WriteProcessedLogMarker(string processedLogFile)
        {
            bool writtenSuccessfully = true;

            try
            {
                // Get just the filename from the path as we will create a 0 length file to track we parsed later
                string parsedLogFileName = Path.GetFileName(processedLogFile);
                string markerFileName = $"{Configuration.ParsedCombatLogsFilePath}{parsedLogFileName}{Configuration.ParsedCombatLogsExtensionAddon}";

                // Fast Exit if already exists
                if (File.Exists(markerFileName)) { return writtenSuccessfully; }

                // Directory has not been created yet
                if (!Directory.Exists(Configuration.ParsedCombatLogsFilePath))
                {
                    // Create the directory and make it hidden
                    var dirInfo = Directory.CreateDirectory(Configuration.ParsedCombatLogsFilePath);
                    dirInfo.Attributes |= FileAttributes.Hidden;
                }

                // Create the marker file
                using var fs = File.Create($"{Configuration.ParsedCombatLogsFilePath}{parsedLogFileName}{Configuration.ParsedCombatLogsExtensionAddon}");
            }
            catch (Exception ex)
            {
                // Silent failure. All this means is that the files will be parsed again, which is super quick
                // The DB will not insert the data again...
                writtenSuccessfully = false;
                _ = Logger.Log($"[ERROR] Error writing parsed log marker: {ex.Message}");
            }

            return writtenSuccessfully;
        }

        #endregion


    }
}
