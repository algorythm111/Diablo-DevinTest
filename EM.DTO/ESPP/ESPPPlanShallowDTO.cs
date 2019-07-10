using System;

namespace EM.DTO.ESPP
{
    public class ESPPPlanShallowDTO
    {
        public string AccountingChoice { get; set; }//enum
        public bool AllowReset { get; set; }
        public bool? AllowAmountContrib { get; set; }
        public bool? AllowPercentContrib { get; set; }
        public bool AllowWithdrawals { get; set; }
        public decimal? AmountContribMax { get; set; }
        public decimal? AmountContribMin { get; set; }
        public decimal? AnnualCashContributionLimit { get; set; }
        public int? AnnualSharesLimit { get; set; }
        public string ApplyMidcycleChangeTo { get; set; }//enum
        public string BlackScholesCalcType { get; set; }//enum
        public string CalendarFiscalYear { get; set; }//enum
        public string ClientPlanID { get; set; }
        public int? CompanyLimitPerPurchase { get; set; }
        public decimal? DiscountRate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string EnrollmentsRollForward { get; set; }
        public string ESPPPlanGrantDateDefiniton { get; set; }//enum
        public string EsppPurchasePriceBasis { get; set; }//enum
        public DateTime? ExpirationDate { get; set; }
        public string FractionRefund { get; set; }//enum
        public bool HyperbolicForfeitureRate { get; set; }
        public int Id { get; set; }
        public bool IncludeIntExpense { get; set; }
        public bool InclSuspendInDecrease { get; set; }
        public bool LockoutPeriodAllowWithdraw { get; set; }
        public string LockoutPeriodText { get; set; }
        public int? LockoutPriortoPP { get; set; }
        public string MidcycleChangesAllowed { get; set; }//enum
        public int? MidcycleChngAllowedTimes { get; set; }
        public int? MidcycleDecAlllowedTimes { get; set; }
        public string MidcycleDecreases { get; set; }//enum
        public int? MidcycleIncAllowedTimes { get; set; }
        public string MidcycleIncreases { get; set; }//enum
        public int? OfferingPeriodDurationMonths { get; set; }
        public string OfferingPeriodUnits { get; set; }//enum
        public int? OfferingShareLimit { get; set; }
        public string OverlimitRefund { get; set; }//enum
        public string ParticipantSuspedText { get; set; }
        public string ParticipantWdContribSuspendOption { get; set; }//enum
        public string ParticipantWdText { get; set; }
        public string PayrollDeductionsText { get; set; }
        public decimal? PercentContribMax { get; set; }
        public decimal? PercentContribMin { get; set; }
        public string PlanName { get; set; }
        public int? PlanNumber { get; set; }
        public int? PurchaseDurationMonths { get; set; }
        public int? PurchasesShareLimit { get; set; }
        public bool Qualified423Plan { get; set; }
        public bool RestrictToSingleOfferingPeriod { get; set; }
        public string RollForwardOn { get; set; }//enum
        public int? SecurityId { get; set; }
        public int? SingleContributionLimit { get; set; }
        public string TerminationContribType { get; set; }//enum
        public decimal? TotalCashContributionLimit { get; set; }
        public bool UseCertentforEligibility { get; set; }
        public int? WithdrawBeforeXDays { get; set; }
    }
}
