namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    internal class MissingSupabaseUploadTokenException : Exception
    {
        public MissingSupabaseUploadTokenException(string message) : base(message)
        {
        }
        public MissingSupabaseUploadTokenException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
