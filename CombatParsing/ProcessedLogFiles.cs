using System;
using System.Collections.Generic;
using System.Text;

namespace GW2_WvW_Attendance_Uploader
{
    internal class CombatLogFilesHelper
    {
        public static (bool, int, List<string>?, string?) RetrieveCombatLogInformation()
        {
            bool success = true;
            int parsedCount = 0;
            List<string>? unparsedLogs = null;
            string? message = null;

            try
            {
                // Before we do anything, we need to ensure the parsed logs folder exists
                if (!Directory.Exists(Configuration.ParsedCombatLogsFilePath))
                { Directory.CreateDirectory(Configuration.ParsedCombatLogsFilePath); }

                // If the combat directory does not exist, we can't proceed there either
                if (!Directory.Exists(Configuration.ArcDPSCombatLogFilePath))
                { throw new Exception("ArcDPS folder not found. Please select a new path."); }

                // 1. Load already-parsed filenames from your marker folder (strips ".parsed")
                HashSet<string> alreadyParsed = Directory
                    .EnumerateFiles(Configuration.ParsedCombatLogsFilePath, "*.parsed")
                    .Select(Path.GetFileNameWithoutExtension)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase)!;

                // 2. Stream source logs and keep only the ones not in the HashSet
                unparsedLogs = Directory
                    .EnumerateFiles(Configuration.ArcDPSCombatLogFilePath, "*.zevtc", SearchOption.AllDirectories)
                    .Where(fullPath => !alreadyParsed.Contains(Path.GetFileName(fullPath)))
                    .ToList(); ;

                parsedCount = alreadyParsed.Count();
            }
            catch (Exception ex)
            {
                message = ex.Message;
                success = false;
            }

            return (success, parsedCount, unparsedLogs, message);
        }
        public static bool WriteProcessedLogMarkers(List<(string FilePath, FightMetadata Data)> logList)
        {
            if(logList == null || logList.Count == 0) { return true; } // nothing to do

            foreach(var log in logList)
            {
                WriteProcessedLogMarker(log.FilePath);
            }

            return true;
        }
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
                writtenSuccessfully = false;
                _ = Logger.Log($"[ERROR] Error writing parsed log marker: {ex.Message}");
            }

            return writtenSuccessfully;
        }
    }
}
