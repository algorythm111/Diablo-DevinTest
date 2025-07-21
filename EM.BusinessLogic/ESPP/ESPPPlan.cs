using System;
using System.Collections.Generic;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Securities;
using FluentValidation.Results;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.ESPP.Validation;
using Datadog.Trace.Annotations;


namespace EM.BusinessLogic.ESPP
{
    public class ESPPPlan : BaseEntity
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public string ClientPlanName { get; set; }
        public int PlanNumber { get; set; }
        public string ClientPlanID { get; set; }
        public Security Security { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public char? Qualified423Plan { get; set; }
        public bool? UseCertentforEligibility { get; set; }
        public bool? AllowReset { get; set; }
        public bool? RestrictToSingleOfferingPeriod { get; set; }
        public int? OfferingPeriodDurationMonths { get; set; }
        public string OfferingPeriodUnits { get; set; }
        public string EnrollmentsRollForward { get; set; }
        public decimal? DiscountRate { get; set; }
        public int? PurchaseDurationMonths { get; set; }
        public ESPPPurchasePriceBasis? EsppPurchasePriceBasis { get; set; }
        public ESPPPlanGrantDateDefinition? ESPPPlanGrantDateDefiniton { get; set; }
        public ESPPPlanPostPurchaseResidualHandling? FractionRefund { get; set; }
        public int? RoundingPrecision { get; set; }
        public ESPPPlanPostPurchaseResidualHandling? OverlimitRefund { get; set; }
        public  TerminationContributionTreatment? TerminationContribType { get; set; }


        public int? OfferingShareLimit { get; set; }
        public int? PurchasesShareLimit { get; set; }
        public decimal? TotalCashContributionLimit { get; set; }
        public int? SingleContributionLimit { get; set; }
        public int? CompanyLimitPerPurchase { get; set; }
        public int? AnnualSharesLimit { get; set; }
        public decimal? AnnualCashContributionLimit { get; set; }
        public string CalendarFiscalYear { get; set; }
        public ESPPPlanBlackScholesCalcType? BlackScholesCalcType { get; set; }
        public ESPPPlanAccounting? AccountingChoice { get; set; }
        public bool? HyperbolicForfeitureRate { get; set; }
        public bool? IncludeIntExpense { get; set; }

        public List<ESPPPlanFMVDefinition> PlanFMVDefinitions { get; set; }

        public bool? AllowPercentContrib { get; set; }
        public bool? AllowAmountContrib { get; set; }
        public decimal? PercentContribMin { get; set; }
        public decimal? PercentContribMax { get; set; }
        public decimal? AmountContribMin { get; set; }
        public decimal? AmountContribMax { get; set; }

        public string PayrollDeductionsText { get; set; }

        public int? LockoutPriortoPP { get; set; }
        public string LockoutPeriodText { get; set; }
        public ESPPPlanMidCycleIncrease  MidcycleIncreases { get; set; }
        public ESPPPlanMidCycleDecrease MidcycleDecreases { get; set; }
        public int? MidcycleIncAllowedTimes { get; set; }
        public int? MidcycleDecAlllowedTimes { get; set; }
        public string ShowIncAndDec { get; set; }
        public int? MidcycleChangeAlllowedTimes { get; set; }
        public ESPPMidCycleChange MidcycleChanges { get; set; }
        public int? MidcycleChangeAllowedTimes { get; set; }
        public bool? AllowWithdrawals { get; set; }
        public bool? AllowLockoutWithdrawal { get; set; }
        public bool? IncSuspendAsDecrease { get; set; }
        public ESPPPlanParticpantWdSuspendRefund ParticipantWdContribSuspendOption { get; set; }
        public string ParticipantWdText { get; set; }
        public string ParticipantSuspedText { get; set; }
        public decimal? WithdrawBeforeXDays { get; set; }

        public List<ESPPPlanReserve> PlanReserves { get; set; }

        public DateTime? EntryDate { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public int? LastModUserId { get; set; }
        public decimal? ReserveShares { get; set; }
        public string RollForwardOn { get; set; }
        public string ApplyMidcycleChangeTo { get; set; }
        public bool AllowFractionalPenny { get; set; }
        public bool Allow25KforNotApprovedPlan { get; set; }
        public bool ExportOpenEnrollmentElections { get; set; }
        public string PlanCurrency { get; set; }
        public bool UseShareWithholding { get; set; }

        public ESPPPlan()
        {
            PlanFMVDefinitions = new List<ESPPPlanFMVDefinition>();
            PlanReserves = new List<ESPPPlanReserve>();
        }

        [Trace]
        public ISaveResult Save(int companyId, int userId, IESPPValidationRepository validatonRepo, IESPPPlansRepository repo)
        {
            var validationResult = Validate(validatonRepo, companyId);
            IsValid = validationResult.IsValid;
            if (IsValid)
            {
                return repo.SaveEsppPlan(userId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Trace]
        public ValidationResult Validate(IESPPValidationRepository repo, int companyId)
        {
            var validator = new ESPPPlanValidator(repo, companyId);
            var validationResult = validator.Validate(this);
            return validationResult;
        }
    }
}

