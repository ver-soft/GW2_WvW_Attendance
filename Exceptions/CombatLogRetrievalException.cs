namespace GW2_WvW_Attendance_Uploader.Exceptions
{
    internal class CombatLogRetrievalException : Exception
    {
        public CombatLogRetrievalException(string message) : base(message)
        {
        }
        public CombatLogRetrievalException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
