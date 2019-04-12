namespace EM.DTO.Awards
{
    public class PSUMDTO : PerformanceRestrictedAwardDTO
    {
        public override string AwardType => "PSUM"; // enum
        public string DividendEquivalentType { get; set; } // enum
        public decimal TargetDEUSharesGranted { get; set; }
        public decimal DEUSharesScheduledToVest { get; set; }
        public decimal DEUSharesCancelledDueToPerformance { get; set; }
        public decimal DEUIncrementalShares { get; set; }
        public decimal ActualDEUSharesEarned { get; set; }
    }
}
