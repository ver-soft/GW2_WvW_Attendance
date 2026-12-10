namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    internal class NoCombatLogsToParseException : Exception
    {
        public NoCombatLogsToParseException(string message) : base(message)
        {
        }
        public NoCombatLogsToParseException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
