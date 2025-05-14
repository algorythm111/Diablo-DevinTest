namespace EM.DTO.PourOver
{
    public class PourOverGetDto : PourOverBase
    {
        public int Id { get; set; }
        public string ActivityType { get; set; }
        public string SourcePlanName { get; set; }
        public string TargetPlanName { get; set; }
    }
}
