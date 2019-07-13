using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using System;


namespace EM.BusinessLogic.ESPP
{
    public class ESPPPlanShallow : BaseEntity
    {
        public ESPPPlanAccounting AccountingChoice { get; set; }
        public bool? AllowAmountContrib { get; set; }
        public bool? AllowPercentContrib { get; set; }
        public bool AllowWithdrawals { get; set; }
        public decimal? AmountContribMax { get; set; }
        public decimal? AmountContribMin { get; set; }
        public ESPPPlanBlackScholesCalcType BlackScholesCalcType { get; set; }
        public string ClientPlanID { get; set; }
        public int? CompanyLimitPerPurchase { get; set; }
        public decimal? DiscountRate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string EnrollmentsRollForward { get; set; }
        public ESPPPlanGrantDateDefinition ESPPPlanGrantDateDefiniton { get; set; }
        public ESPPPurchasePriceBasis EsppPurchasePriceBasis { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public ESPPPlanPostPurchaseResidualHandling FractionRefund { get; set; }
        public bool HyperbolicForfeitureRate { get; set; }
        public bool IncludeIntExpense { get; set; }
        public string LockoutPeriodText { get; set; }
        public int? LockoutPriortoPP { get; set; }
        public int? MidcycleDecAlllowedTimes { get; set; }
        public ESPPPlanMidCycleDecrease? MidcycleDecreases { get; set; }
        public int? MidcycleIncAllowedTimes { get; set; }
        public ESPPPlanMidCycleIncrease? MidcycleIncreases { get; set; }
        public int? OfferingPeriodDurationMonths { get; set; }
        public string OfferingPeriodUnits { get; set; }
        public int? OfferingShareLimit { get; set; }
        public ESPPPlanPostPurchaseResidualHandling OverlimitRefund { get; set; }
        public string ParticipantSuspedText { get; set; }
        public ESPPPlanParticpantWdSuspendRefund ParticipantWdContribSuspendOption { get; set; }
        public string ParticipantWdText { get; set; }
        public string PayrollDeductionsText { get; set; }
        public decimal? PercentContribMax { get; set; }
        public decimal? PercentContribMin { get; set; }
        public string PlanName { get; set; }
        public int? PlanNumber { get; set; }
        public int? PurchaseDurationMonths { get; set; }
        public int? PurchasesShareLimit { get; set; }
        public bool Qualified423Plan { get; set; }
        public int? SecurityId { get; set; }
        public int? SingleContributionLimit { get; set; }
        public TerminationContributionTreatment TerminationContribType { get; set; }
        public decimal? TotalCashContributionLimit { get; set; }
        public bool UseCertentforEligibility { get; set; }
    }
}

