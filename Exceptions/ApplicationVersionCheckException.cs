namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    internal class ApplicationVersionCheckException : Exception
    {
        public ApplicationVersionCheckException(string message) : base(message)
        {
        }
        public ApplicationVersionCheckException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
