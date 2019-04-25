namespace EM.DTO.ESPP
{
    public class ElectionSettingsDTO
    {
        public bool AllowPercentBasedContributions { get; set; }
        public bool AllowAmountBasedContributions { get; set; }
        public decimal? MinimumPercentBasedContribution { get; set; }
        public decimal? MaximumPercentBasedContribution { get; set; }
        public decimal? MinimumAmountBasedContribution { get; set; }
        public decimal? MaximumAmountBasedContribution { get; set; }
        public string PayrollDeductionsPortalInstuctions { get; set; }
        public string ShowIncAndDec { get; set; }
        public string MidcycleIncreases { get; set; } //enum
        public string MidcycleDecreases { get; set; } //enum
        public string MidcycleChanges { get; set; } //enum
        public bool EnablePeriodLockout { get; set; }
        public decimal? PurchasePeriodLockoutDays { get; set; }
        public int? TotalIncreasesAllowed { get; set; }
        public int? TotalDecreasesAllowed { get; set; }
        public int? TotalChangesAllowed { get; set; }
        public bool AllowWithdrawals { get; set; }
        public bool AllowLockoutWithdrawal { get; set; }
        public bool IncSuspendAsDecrease { get; set; }
        public string LockoutPortalInstructions { get; set; }
        public string WithdrawalPortalInstructions { get; set; }
        public string SuspensionPortalInstruction { get; set; }
        public string ParticipantWdContribSuspendOption { get; set; }
        public int? WithdrawBeforeXDays { get; set; }
        public string ApplyMidcycleChangeTo { get; set; }
    }
}
