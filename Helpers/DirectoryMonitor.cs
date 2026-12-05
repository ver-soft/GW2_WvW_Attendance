using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace GW2_WvW_Attendance_Uploader
{
    public class DirectoryMonitor : IDisposable
    {
        private readonly FileSystemWatcher _watcher;

        // Fires only AFTER the file is completely written and unlocked
        public event Action<string>? FileReady;

        public DirectoryMonitor(string path, string filter = "*.zevtc")
        {
            _watcher = new FileSystemWatcher(path)
            {
                IncludeSubdirectories = true,
                NotifyFilter = NotifyFilters.FileName,
                Filter = filter,
                InternalBufferSize = 65536 // Optional: 64 KB buffer prevents dropped events
            };

            _watcher.Created += OnFileDetected;
            _watcher.Renamed += OnFileDetected; // <-- Catches files renamed to *.zevtc after compression
            _watcher.Error += OnError;
        }

        public void Start() => _watcher.EnableRaisingEvents = true;
        public void Stop() => _watcher.EnableRaisingEvents = false;

        private async void OnFileDetected(object sender, FileSystemEventArgs e)
        {
            // Offload the wait so we don't block the FileSystemWatcher thread
            if (await WaitForFileReadyAsync(e.FullPath))
            {
                FileReady?.Invoke(e.FullPath);
            }
        }

        private static async Task<bool> WaitForFileReadyAsync(string filePath, int maxRetries = 20, int delayMs = 250)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    // Attempt to open with FileShare.None. 
                    // If another process is still writing, this throws an IOException.
                    using FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
                    return true;
                }
                catch (FileNotFoundException)
                {
                    // File was deleted or moved before it finished (e.g., temporary file)
                    return false;
                }
                catch (IOException)
                {
                    // File is still locked/in-flight; wait and retry
                    await Task.Delay(delayMs);
                }
            }

            return false; // Timed out waiting for lock to release
        }

        private void OnError(object sender, ErrorEventArgs e) =>
            _ = Logger.Log($"[ERROR] Watcher error: {e.GetException()?.Message}");

        public void Dispose()
        {
            Stop();
            _watcher.Created -= OnFileDetected;
            _watcher.Renamed -= OnFileDetected;
            _watcher.Error -= OnError;
            _watcher.Dispose();
        }
    }


}
