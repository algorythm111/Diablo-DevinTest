namespace EM.DTO.Awards
{
    public class CRSUDTO : RestrictedAwardDTO
    {
        public override string AwardType => "CRSU";
        public string DividendEquivalentType { get; set; } // enum
        public decimal TargetDEUSharesGranted { get; set; }
        public decimal DEUSharesScheduledToVest { get; set; }
        public decimal DEUSharesCancelledDueToPerformance { get; set; }
        public decimal DEUIncrementalShares { get; set; }
        public decimal ActualDEUSharesEarned { get; set; }
    }
}
