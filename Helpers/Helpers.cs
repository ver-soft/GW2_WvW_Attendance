
using Microsoft.Win32;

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

        #region Directory Monitoring

        public static (bool, string) StartMonitoringDirectory(string directoryPath, FileSystemEventHandler onChangedHandler)
        {
            bool isSuccess = true;
            string returnString = string.Empty;
            try
            {
                if (Directory.Exists(directoryPath))
                {
                    FileSystemWatcher watcher = new FileSystemWatcher
                    {
                        Path = directoryPath,
                        NotifyFilter = NotifyFilters.LastWrite,
                        Filter = "*.zevtc"
                    };
                    watcher.Changed += onChangedHandler;
                    watcher.EnableRaisingEvents = true;
                    returnString = $"[INFO] Monitoring directory: {directoryPath}";
                }
                else
                {
                    isSuccess = false;
                    returnString = $"[ERROR] Directory does not exist: {directoryPath}";
                }
            }
            catch (Exception ex)
            {
                isSuccess = false;
                returnString = $"[ERROR] Unable to monitor directory: {ex.Message}";
            }
            return (isSuccess, returnString);
        }

        public static (bool, string) StopMonitoringDirectory(string directoryPath, FileSystemEventHandler onChangedHandler)
        {
            bool isSuccess = true;
            string returnString = string.Empty;

            try
            {
                if (Directory.Exists(directoryPath))
                {
                    FileSystemWatcher watcher = new FileSystemWatcher
                    {
                        Path = directoryPath,
                        NotifyFilter = NotifyFilters.LastWrite,
                        Filter = "*.zevtc"
                    };
                    watcher.Changed += onChangedHandler;
                    watcher.EnableRaisingEvents = true;
                    returnString = $"[INFO] Monitoring directory: {directoryPath}";
                }
                else
                {
                    isSuccess = false;
                    returnString = $"[ERROR] Directory does not exist: {directoryPath}";
                }
            }
            catch (Exception ex)
            {
                isSuccess = false;
                returnString = $"[ERROR] Unable to monitor directory: {ex.Message}";
            }

            return (isSuccess, returnString);
        }

        #endregion
    }
}
