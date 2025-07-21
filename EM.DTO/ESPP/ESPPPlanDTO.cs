using System;
using EM.DTO.Securities;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPPlanDTO
    {
        public int Id { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public string ClientPlanName { get; set; }
        public int PlanNumber { get; set; }
        public string ClientPlanID { get; set; }
        public SecurityDTO Security { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public char Qualified423Plan { get; set; }
        public bool UseCertentforEligibility { get; set; }
        public bool AllowReset { get; set; }
        public int OfferingPeriodDurationMonths { get; set; }
        public string OfferingPeriodUnits { get; set; }
        public string EnrollmentsRollForward { get; set; }
        public decimal DiscountRate { get; set; }
        public int PurchaseDurationMonths { get; set; }
        public string EsppPurchasePriceBasis { get; set; } //enum
        public string ESPPPlanGrantDateDefiniton { get; set; } //enum
        public string FractionRefund { get; set; } //enum
        public int RoundingPrecision { get; set; }
        public string OverlimitRefund { get; set; } //enum
        public string TerminationContribType { get; set; } //enum


        public int OfferingShareLimit { get; set; }
        public int PurchasesShareLimit { get; set; }
        public decimal TotalCashContributionLimit { get; set; }
        public int SingleContributionLimit { get; set; }
        public int CompanyLimitPerPurchase { get; set; }
        public int AnnualSharesLimit { get; set; }
        public decimal AnnualCashContributionLimit { get; set; }
        public string CalendarFiscalYear { get; set; }

        public string BlackScholesCalcType { get; set; }  //enum
        public string  AccountingChoice { get; set; } //enum
        public bool HyperbolicForfeitureRate { get; set; }
        public bool IncludeIntExpense { get; set; }

        public List<ESPPPlanFMVDefinitionDTO> PlanFMVDefinitions { get; set; }

        public bool AllowPercentContrib { get; set; }
        public bool AllowAmountContrib { get; set; }
        public decimal PercentContribMin { get; set; }
        public decimal PercentContribMax { get; set; }
        public decimal AmountContribMin { get; set; }
        public decimal AmountContribMax { get; set; }

        public string PayrollDeductionsText { get; set; }

        public int LockoutPriortoPP { get; set; }
        public string LockoutPeriodText { get; set; }
        public string MidcycleIncreases { get; set; } //enum
        public string MidcycleDecreases { get; set; } //enum
        public string ShowIncAndDec { get; set; }
        public string MidcycleChanges { get; set; } //enum
        public int MidcycleChangeAllowedTimes { get; set; }
        public int MidcycleIncAllowedTimes { get; set; }
        public int MidcycleDecAlllowedTimes { get; set; }
        public bool AllowWithdrawals { get; set; }
        public bool AllowLockoutWithdrawal { get; set; }
        public bool IncSuspendAsDecrease { get; set; }

        public string ParticipantWdContribSuspendOption { get; set; }
        public string ParticipantWdText { get; set; }
        public string ParticipantSuspedText { get; set; }
        public int WithdrawBeforeXDays { get; set; }
        public List<ESPPPlanReserveDTO> PlanReserves { get; set; }

        public DateTime EntryDate { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public decimal ReserveShares { get; set; }
        public string RollForwardOn { get; set; }
        public string ApplyMidcycleChangeTo { get; set; }
        public bool? RestrictToSingleOfferingPeriod { get; set; }
        public bool AllowFractionalPenny { get; set; }
        public bool Allow25KforNotApprovedPlan { get; set; }
        public bool ExportOpenEnrollmentElections { get; set; }
        public string PlanCurrency { get; set; }
        public bool UseShareWithholding { get; set; }
    }
}
