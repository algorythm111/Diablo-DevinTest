using System;

namespace EM.DTO.ESPP
{
    public class ESPPOfferingPeriodShallowDTO
    {
        public decimal? AggregateShareLimit { get; set; }
        public bool AllowAmountBasedContributions { get; set; }
        public bool AllowLockoutWithdrawal { get; set; }
        public bool AllowPercentBasedContributions { get; set; }
        public bool AllowWithdrawals { get; set; }
        public decimal? AnnualCashContributionLimit { get; set; }
        public int? AnnualSharesLimit { get; set; }
        public string ApplyMidcycleChangeTo { get; set; }//enum
        public DateTime? BeginDate { get; set; }
        public string CalendarFiscalYear { get; set; }//enum
        public string Description { get; set; }
        public decimal? DiscountRate { get; set; }
        public bool EnableDecreaseAndIncreaseLimits { get; set; }
        public bool EnablePeriodLockout { get; set; }
        public DateTime? EndDate { get; set; }
        public int EsppPlanId { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public int? GrantPackageCodeId { get; set; }
        public bool IncSuspendAsDecrease { get; set; }
        public int Id { get; set; }
        public string LockoutPortalInstructions { get; set; }
        public decimal? MaximumAmountBasedContribution { get; set; }
        public decimal? MaximumPercentBasedContribution { get; set; }
        public string MidcycleChanges { get; set; }//enum
        public string MidcycleDecreases { get; set; }//enum	
        public string MidcycleIncreases { get; set; }//enum	
        public decimal? MinimumAmountBasedContribution { get; set; }
        public decimal? MinimumPercentBasedContribution { get; set; }
        public decimal? OfferingPeriodDuration { get; set; }
        public string OfferingPeriodUnits { get; set; }//enum
        public string OfferingPeriodNumber { get; set; }
        public string OfferingPeriodUserCode1 { get; set; }
        public string OfferingPeriodUserCode2 { get; set; }
        public decimal? OfferingShareLimit { get; set; }
        public string ParticipantWdContribSuspendOption { get; set; }//enum
        public string PayrollDeductionsPortalInstuctions { get; set; }
        public decimal? PurchasePeriodDuration { get; set; }
        public int? PurchasePeriodLockoutDays { get; set; }
        public decimal? PurchaseShareLimit { get; set; }
        public decimal? PurchaseTotalCashLimit { get; set; }
        public DateTime? ResetDate { get; set; }
        public string RollForwardEnrollments { get; set; }
        public string RollForwardOn { get; set; }//enum
        public int? RollForwardToOfferingPeriodId { get; set; }
        public decimal? SingleCashContributionLimit { get; set; }
        public string Status { get; set; }//enum	
        public string SuspensionPortalInstruction { get; set; }
        public string TerminationContributionTreatment { get; set; }//enum
        public int? TotalChangesAllowed { get; set; }
        public int? TotalDecreasesAllowed { get; set; }
        public int? TotalIncreasesAllowed { get; set; }
        public bool UseCertentForEligibility { get; set; }
        public string WithdrawalPortalInstructions { get; set; }
        public int? WithdrawBeforeXDays { get; set; }
    }
}
