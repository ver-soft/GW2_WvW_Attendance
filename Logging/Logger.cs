namespace GW2_WvW_Attendance_Uploader
{
    internal class Logger
    {
        // Only allow 1 thread to enter at a time
        private static readonly SemaphoreSlim _fileLock = new SemaphoreSlim(1, 1);

        // ---------------------------------------------
        // Log a standard message to the log file 
        // Make it thread safe so multiple threads can log at the same time
        // ---------------------------------------------
        internal static async Task Log(string message)
        {
            // Ensure the log directory exists
            if (!string.IsNullOrEmpty(Configuration.LogFilePath))
            {
                Directory.CreateDirectory(Configuration.LogFilePath);
            }

            // Asynchronously wait until the other thread is completely done
            await _fileLock.WaitAsync();

            try
            {
                // Append the log message to the log file
                using (StreamWriter logFileWriter = new StreamWriter(Configuration.LogFileName, append: true))
                {
                    await logFileWriter.WriteLineAsync($"{DateTime.Now:HH:mm:ss} - {message}");
                }
            }
            finally
            {
                // Release the lock
                _fileLock.Release();
            }
        }

        // ---------------------------------------------
        // We don't want clutter on the users drive so 
        // we will only keep x days of logs
        // ---------------------------------------------
        internal static void CleanupOldLogs(int maxLogs)
        {
            // Implement logic to clean up old log files, keeping only the most recent 'maxLogs' files.
            // Get the list of log files in the log directory
            string[] logFiles = Directory.GetFiles(Configuration.LogFilePath, "*.log");

            // If there are more log files than the maximum allowed, delete the oldest ones
            if (maxLogs < logFiles.Length)
            {
                // Sort the log files by creation time (most recent first)
                Array.Sort(logFiles, (x, y) => File.GetCreationTime(y).CompareTo(File.GetCreationTime(x)));

                // Delete the oldest log files
                for(int i = maxLogs; i < logFiles.Length; i++)
                {
                    File.Delete(logFiles[i]);
                }
            }
        }
    }
}
