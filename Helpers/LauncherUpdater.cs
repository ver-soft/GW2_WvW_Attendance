using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace GW2_WvW_Attendance_Uploader.Helpers
{
    internal class LauncherUpdater
    {
        /// <summary>
        /// This is the function used by the self update to run the swap delete etc
        /// </summary>
        /// <param name="targetExePath"></param>
        /// <param name="downloadedExePath"></param>
        internal static void LaunchUpdaterAndExit(string targetExePath, string downloadedExePath)
        {
            int currentPid = Environment.ProcessId;
            string batPath = Path.Combine(Path.GetTempPath(), "update_app.bat");

            // Batch script logic:
            // 1. Wait until the current process ID disappears (file lock is released)
            // 2. Force-move the new .exe over the old .exe
            // 3. Relaunch the updated .exe
            // 4. Delete this batch script
            string script = $@"
@echo off
:waitloop
tasklist /FI ""PID eq {currentPid}"" 2>NUL | find /I /N ""{currentPid}"">NUL
if ""%ERRORLEVEL%""==""0"" (
    timeout /t 1 /nobreak > NUL
    goto waitloop
)
move /Y ""{downloadedExePath}"" ""{targetExePath}""
start """" ""{targetExePath}""
del ""%~f0""
";

            File.WriteAllText(batPath, script);

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/C \"{batPath}\"",
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true,
                UseShellExecute = false
            };

            Process.Start(psi);

            // Close the app completely (especially important if you use a system tray icon!)
            Application.Exit();
        }
    }
}
