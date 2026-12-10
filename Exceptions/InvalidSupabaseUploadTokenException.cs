namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    public class InvalidSupabaseUploadTokenException : Exception
    {
        public InvalidSupabaseUploadTokenException(string message) : base(message)
        {
        }
        public InvalidSupabaseUploadTokenException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
