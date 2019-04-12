namespace EM.DTO.Awards
{
    public class RSUDTO : RestrictedAwardDTO
    {
        public override string AwardType => "RSU"; // enum
        public decimal PurchasePrice { get; set; }
        public string DividendEquivalentType { get; set; } // enum
        public decimal TargetDEUSharesGranted { get; set; }
        public decimal DEUSharesScheduledToVest { get; set; }
        public decimal DEUSharesCancelledDueToPerformance { get; set; }
        public decimal DEUIncrementalShares { get; set; }
        public decimal ActualDEUSharesEarned { get; set; }
    }
}
