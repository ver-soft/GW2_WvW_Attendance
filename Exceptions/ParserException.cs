namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    public class ParserException : Exception
    {
        public ParserException(string message) : base(message)
        {
        }
        public ParserException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
