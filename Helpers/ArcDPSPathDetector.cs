namespace GW2_WvW_Attendance_Uploader.Helpers
{
    using System;
    using System.IO;
    using Microsoft.Win32;

    public static class ArcDpsPathDetector
    {
        /// <summary>
        /// This is only utilized on the first time startup, reinstall, or deletion of the configuration file
        /// The function attempts to detect the ArcDPS folder location and if cannot, returns what would be the default
        /// </summary>
        /// <returns></returns>
        public static string DetectCombatLogDirectory()
        {
            // 1. Try reading a custom path from arcdps.ini in the GW2 install directory
            string? gw2Dir = FindGW2InstallDirectory();
            if (!string.IsNullOrEmpty(gw2Dir))
            {
                string iniPath = Path.Combine(gw2Dir, "addons", "arcdps", "arcdps.ini");
                string? customLogPath = ReadLogPathFromIni(iniPath);

                if (!string.IsNullOrEmpty(customLogPath) && Directory.Exists(customLogPath))
                    return Path.TrimEndingDirectorySeparator(customLogPath);
            }

            // 2. Fall back to the standard Documents folder (handles OneDrive redirection automatically)
            string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string defaultLogPath = Path.Combine(docsPath, "Guild Wars 2", "addons", "arcdps", "arcdps.cbtlogs");

            return defaultLogPath; // We can handle the not found later as it will just return no files
        }

        /// <summary>
        /// Function to attempt to find the GW2 install directory
        /// </summary>
        /// <returns></returns>
        private static string? FindGW2InstallDirectory()
        {
            // Check standard 64-bit ArenaNet / Steam registry keys
            string[] registryPaths =
            {
                @"SOFTWARE\ArenaNet\Guild Wars 2",
                @"SOFTWARE\WOW6432Node\ArenaNet\Guild Wars 2"
            };

            foreach (string regPath in registryPaths)
            {
                using RegistryKey? key = Registry.LocalMachine.OpenSubKey(regPath);
                if (key?.GetValue("Path") is string exePath && !string.IsNullOrWhiteSpace(exePath))
                {
                    string? dir = Path.GetDirectoryName(exePath);
                    if (Directory.Exists(dir))
                        return dir;
                }
            }

            // Check common default installation folders
            string[] commonFolders =
            {
                @"C:\Program Files\Guild Wars 2",
                @"C:\Program Files (x86)\Steam\steamapps\common\Guild Wars 2"
            };

            foreach (string folder in commonFolders)
            {
                if (Directory.Exists(folder))
                    return folder;
            }

            return null;
        }

        /// <summary>
        /// Attempt to find the path from the ArcDPS ini file
        /// </summary>
        /// <param name="iniPath"></param>
        /// <returns></returns>
        private static string? ReadLogPathFromIni(string iniPath)
        {
            if (!File.Exists(iniPath))
                return null;

            foreach (string rawLine in File.ReadLines(iniPath))
            {
                string line = rawLine.Trim();
                if (line.StartsWith("boss_encounter_path=", StringComparison.OrdinalIgnoreCase))
                {
                    string value = line.Substring("boss_encounter_path=".Length).Trim();
                    return string.IsNullOrWhiteSpace(value) ? null : value;
                }
            }

            return null;
        }
    }

}
