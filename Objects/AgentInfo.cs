
namespace GW2_WvW_Attendance_Uploader
{
    public class AgentInfo
    {
        public string CharacterName { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public ulong AgentAddress { get; set; }
        public ushort BossID { get; set; }
        public DateTime EncounterDate { get; set; } = DateTime.MinValue;
    }
}
