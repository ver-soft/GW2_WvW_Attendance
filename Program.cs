namespace GW2_WvW_Attendance_Uploader
{
    internal static class Program
    {
        private static Mutex? _mutex;
        private const string mutexName = "Global\\GW2_WvW_Attendance_Uploader_9F8E7D6C";
        public const string ShowEventName = "Global\\GW2_WvW_Attendance_Uploader_Show_9F8E7D6C";

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            _mutex = new Mutex(true, mutexName, out bool createdNew);

            if (!createdNew)
            {
                // Another instance is already running
                _ = Logger.Log("[INFO] Another instance of the application is already running. Attempting to activate that instance.");

                // Signal the running instance to restore and focus its window
                if (EventWaitHandle.TryOpenExisting(ShowEventName, out EventWaitHandle? showEvent))
                {
                    using (showEvent)   
                    {
                        showEvent.Set();
                    }
                }

                return;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Create the splash screen
            frmLoading splashScreen = new frmLoading();
            // Show the splash screen
            splashScreen.Show();
            // 2. Initialize the main form, passing the splash screen
            // The constructor of frmMain will run its initialization, but the form remains invisible!
            frmMain mainForm = new frmMain(splashScreen);

            // 3. Check if the main form was successfully initialized or if it should be displayed.
            // If the database validation failed and exited earlier, execution won't even reach here.
            if (!mainForm.IsDisposed)
            {
                Application.Run(mainForm);
            }
        }
    }
}