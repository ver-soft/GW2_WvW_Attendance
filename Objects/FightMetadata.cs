namespace GW2_WvW_Attendance_Uploader
{
    public class FightMetadata
    {
        public string FileName { get; set; } = string.Empty;
        public string EvtcVersion { get; set; } = string.Empty;
        public ushort BossId { get; set; }
        public bool IsWvW => BossId == 1; // Boss ID 1 explicitly denotes a WvW encounter
        public string Category { get; set; } = string.Empty;
        public string Subcategory { get; set; } = string.Empty;
        public string EncounterName { get; set; } = string.Empty;
        public string FileOwnerAccount { get; set; } = string.Empty;
        public string FileOwnerCharacter { get; set; } = string.Empty;
        public DateTime EncounterDateLocal { get; set; } = DateTime.MinValue;
        public List<AgentInfo> Attendees { get; set; } = new();
    }
}
