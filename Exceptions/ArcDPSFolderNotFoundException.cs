namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    public class ArcDPSFolderNotFoundException : Exception
    {
        public ArcDPSFolderNotFoundException(string message) : base(message)
        {
        }
        public ArcDPSFolderNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
