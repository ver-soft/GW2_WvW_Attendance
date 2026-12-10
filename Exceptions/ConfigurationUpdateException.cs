namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    internal class ConfigurationUpdateException : Exception
    {
        public ConfigurationUpdateException(string message) : base(message)
        {
        }
        public ConfigurationUpdateException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
