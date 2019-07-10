using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPOfferingPeriodShallow : BaseEntity
    {
        public decimal? AggregateShareLimit { get; set; }
        public bool AllowAmountBasedContributions { get; set; }
        public bool AllowLockoutWithdrawal { get; set; }
        public bool AllowPercentBasedContributions { get; set; }
        public bool AllowWithdrawals { get; set; }
        public decimal? AnnualCashContributionLimit { get; set; }
        public int? AnnualSharesLimit { get; set; }
        public ESPPApplyMidCycleChangeTo ApplyMidcycleChangeTo { get; set; }
        public DateTime? BeginDate { get; set; }
        public ESPPCalendarFiscalYear? CalendarFiscalYear { get; set; }
        public string Description { get; set; }
        public decimal? DiscountRate { get; set; }
        public bool EnableDecreaseAndIncreaseLimits { get; set; }
        public bool EnablePeriodLockout { get; set; }
        public DateTime? EndDate { get; set; }
        public int EsppPlanId { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public int? GrantPackageCodeId { get; set; }
        public bool IncSuspendAsDecrease { get; set; }
        public string LockoutPortalInstructions { get; set; }
        public decimal? MaximumAmountBasedContribution { get; set; }
        public decimal? MaximumPercentBasedContribution { get; set; }
        public ESPPMidCycleChange MidcycleChanges { get; set; }
        public ESPPPlanMidCycleDecrease MidcycleDecreases { get; set; }
        public ESPPPlanMidCycleIncrease MidcycleIncreases { get; set; }
        public decimal? MinimumAmountBasedContribution { get; set; }
        public decimal? MinimumPercentBasedContribution { get; set; }
        public decimal? OfferingPeriodDuration { get; set; }
        public ESPPOfferingUnits OfferingPeriodUnits { get; set; }
        public string OfferingPeriodNumber { get; set; }
        public string OfferingPeriodUserCode1 { get; set; }
        public string OfferingPeriodUserCode2 { get; set; }
        public decimal? OfferingShareLimit { get; set; }
        public ESPPPlanParticpantWdSuspendRefund ParticipantWdContribSuspendOption { get; set; }
        public string PayrollDeductionsPortalInstuctions { get; set; }
        public decimal? PurchasePeriodDuration { get; set; }
        public int? PurchasePeriodLockoutDays { get; set; }
        public decimal? PurchaseShareLimit { get; set; }
        public decimal? PurchaseTotalCashLimit { get; set; }
        public DateTime? ResetDate { get; set; }
        public string RollForwardEnrollments { get; set; }
        public ESPPRollForwardOn RollForwardOn { get; set; }
        public int? RollForwardToOfferingPeriodId { get; set; }
        public decimal? SingleCashContributionLimit { get; set; }
        public ESPPOfferingPeriodStatus Status { get; set; }
        public string SuspensionPortalInstruction { get; set; }
        public TerminationContributionTreatment? TerminationContributionTreatment { get; set; }
        public int? TotalChangesAllowed { get; set; }
        public int? TotalDecreasesAllowed { get; set; }
        public int? TotalIncreasesAllowed { get; set; }
        public bool UseCertentForEligibility { get; set; }
        public string WithdrawalPortalInstructions { get; set; }
        public int? WithdrawBeforeXDays { get; set; }
    }
}
