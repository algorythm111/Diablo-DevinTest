namespace EM.DTO.Awards
{
    public class AwardPlanDTO
    {
        public decimal Id { get; set; }
        public string Name { get; set; }
        public string EnablePiu { get; set; }
        public string PerfRoundingRule { get; set; }
        public string VestRoundingRule { get; set; }
        public bool HasRules { get; set; }
        public bool EnableMergingAndAcquisation { get; set; }
    }
}
