namespace EM.DTO.Awards
{
    public class CPSUMDTO : PerformanceRestrictedAwardDTO
    {
        public override string AwardType => "CPSUM";
        public string PerformanceScheduleName { get; set; }
        public string PerformanceModel { get; set; }
        public string DividendEquivalentType { get; set; } // enum
        public decimal TargetDEUSharesGranted { get; set; }
        public decimal DEUSharesScheduledToVest { get; set; }
        public decimal DEUSharesCancelledDueToPerformance { get; set; }
        public decimal DEUIncrementalShares { get; set; }
        public decimal ActualDEUSharesEarned { get; set; }
    }
}
