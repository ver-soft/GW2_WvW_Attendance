namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    internal class SupabaseUploadException : Exception
    {
        public int TotalLogFilesParsed { get; set; } = 0;
        public int TotalAttendees { get; set; } = 0;
        public int TotalUniqueAttendees { get; set; } = 0;
        public int TotalAttendeesStoredToDatabase { get; set; } = 0;
        public int TotalSuccessfulCallsToDatabase { get; set; } = 0;
        public TimeSpan TotalTimeSpent { get; set; }
 
        public SupabaseUploadException(string message) : base(message)
        {
        }
        public SupabaseUploadException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
