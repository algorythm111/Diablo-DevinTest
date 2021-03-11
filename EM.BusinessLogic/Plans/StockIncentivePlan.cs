using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Validation;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Plans
{
    public class StockIncentivePlan : BaseEntity
    {
        // public props        
        public int CompanyId { get; set; }
        public bool IsProposed { get; set; }
        public string PlanName { get; set; }
        public int PlanExpirationYears { get; set; }
        public decimal CurrentReserveShares { get; set; }
        public DateTime EffectiveDate { get; set; }
        public PricingModel PricingModel { get; set; }
        public bool UseDividendsInPricing { get; set; }
        public ExpenseAllocation PreAdoptionExpenseAllocation { get; set; }
        public ExpenseAllocation PostAdoptionExpenseAllocationNonPerformanceAwards { get; set; }
        public ExpenseAllocation PostAdoptionExpenseAllocationPerformanceAwards { get; set; }
        public GrantLifeModel GrantLifeModel { get; set; }
        public StraightLineExpensingMethod StraightLineExpensingMethod { get; set; }

        public GrantNumberLevel GrantNumberLevel
        {
            get
            {
                if (_grantNumberLevel != null) return _grantNumberLevel.Value;
                if (GrantNamingRules.Any(x => x.NextNumber > 0)) return GrantNumberLevel.OptionType;
                return GrantNumberLevel.Plan;
            }
            set { _grantNumberLevel = value; }
        }

        public GrantNumberLevel GrantNumberPrefixLevel
        {
            get
            {
                if (_grantNumberPrefixLevel != null) return _grantNumberPrefixLevel.Value;
                if (GrantNamingRules.Any(x => !string.IsNullOrEmpty(x.Prefix))) return GrantNumberLevel.OptionType;
                return GrantNumberLevel.Plan;
            }
            set { _grantNumberPrefixLevel = value; }
        }

        public GrantNumberLevel GrantNumberSuffixLevel
        {
            get
            {
                if (_grantNumberSuffixLevel != null) return _grantNumberSuffixLevel.Value;
                if (GrantNamingRules.Any(x => !string.IsNullOrEmpty(x.Suffix))) return GrantNumberLevel.OptionType;
                return GrantNumberLevel.Plan;
            }
            set { _grantNumberSuffixLevel = value; }

        }

        public string PlanLevelGrantPrefix { get; set; }
        public int PlanLevelNextGrantNumber { get; set; }
        public string PlanlevelGrantSuffix { get; set; }
        public bool CalculateVolatilityDynamically { get; set; }
        public decimal? VolatilityLookbackYears { get; set; }
        public string CompanyPlanId { get; set; }
        public ExpenseStartType ComputeFairValueForPerformanceAwardsAsOf { get; set; }
        public ExpenseStartType AmortizeExpenseAsOf { get; set; }
        public bool ApprovedByShareholders { get; set; }
        public GrantDateMarketPriceType GrantDateMarketPriceType { get; set; }
        public GrantActionSetup DefaultGrantActionSetup { get; set; }
        public bool ParticipateInEarnings { get; set; }
        public RSTaxPaymentMethodTiming WhenToApplyDefaultRSTaxPaymentMethod { get; set; }
        public ReleaseTerm ReleaseTerm { get; set; }
        public bool UseSalePriceToCalcTaxableCompForSellAll { get; set; }
        public bool UseSalePriceToCalcTaxableCompForSellToCover { get; set; }
        public bool TerminationShouldAccelerateVesting { get; set; }
        public int TerminationAccelerationYears { get; set; }
        public int SequenceNumber { get; set; }
        public Security Security { get; set; }
        public VestingTemplate AssumedVestingTemplate { get; set; } = new VestingTemplate();
        public TaxElectionText TaxElectionText { get; set; }
        public List<AwardType> LinkedAwardTypes { get; set; }
        public string ExercisePackage { get; set; }
        public int SharePrecision { get; set; }
        public PiuVestingType PiuVestingType { get; set; }
        public PiuDistributionMethod PiuDistributionMethod { get; set; }
        public bool PiuWithholdDistAtPayout { get; set; }
        public bool PiuReq100PctVesting { get; set; }
        public PiuDistributionAccountingType PiuCashDistAccountingType { get; set; }
        public PiuDistributionAccountingMethod PiuCashDistAccountingMethod { get; set; }
        public PiuDistributionAccountingType PiuStockDistAccountingType { get; set; }
        public PiuDistributionAccountingMethod PiuStockDistAccountingMethod { get; set; }
        public bool PiuIncludeRepurchaseInReserveSharesCalculations { get; set; }
        public bool UseCalculateVolatilityDynamic { get; set; }
        public bool CashExercisePermitted { get; set; }
        public bool VestingOccurs { get; set; }
        public bool VestingAccelerates { get; set; }
        public decimal? AccelerationPercent { get; set; }
        public decimal? AssumedGrantPrice { get; set; }

        // sub components of a plan that need to be retrieved as needed
        public List<ReserveShares> ReserveShares { get; set; }
        public List<ReserveSharesParameter> ReserveSharesParameters { get; set; }
        public List<GrantNamingRule> GrantNamingRules { get; set; }
        public List<PlanProvision> PlanProvisions { get; set; }
        public List<FairMarketValueDefinition> FairMarketValueDefinitions { get; set; }
        public List<RoundingRuleDefinition> RoundingRuleDefinitions { get; set; }
        public List<TaxPaymentConfiguration> TaxPaymentConfigurations { get; set; }
        public List<DividendEquivalentConfiguration> DividendEquivalentConfigurations { get; set; }
        public List<AwardTerminationConfiguration> TerminationConfigurations { get; set; }
        public List<ExercisePaymentShareElectionConfiguration> ExercisePaymentShareElections { get; set; }

        // backing fields
        private GrantNumberLevel? _grantNumberLevel { get; set; }
        private GrantNumberLevel? _grantNumberPrefixLevel { get; set; }
        private GrantNumberLevel? _grantNumberSuffixLevel { get; set; }


        public StockIncentivePlan()
        {
            ReleaseTerm = new ReleaseTerm();
            TaxElectionText = new TaxElectionText();
            LinkedAwardTypes = new List<AwardType>();
            ReserveShares = new List<ReserveShares>();
            ReserveSharesParameters = new List<ReserveSharesParameter>();
            GrantNamingRules = new List<GrantNamingRule>();
            PlanProvisions = new List<PlanProvision>();
            FairMarketValueDefinitions = new List<FairMarketValueDefinition>();
            RoundingRuleDefinitions = new List<RoundingRuleDefinition>();
            TaxPaymentConfigurations = new List<TaxPaymentConfiguration>();
            DividendEquivalentConfigurations = new List<DividendEquivalentConfiguration>();
            TerminationConfigurations = new List<AwardTerminationConfiguration>();
            ExercisePaymentShareElections = new List<ExercisePaymentShareElectionConfiguration>();
        }

        [Transaction]
        public ISaveResult Save(IPlanRepository planRepo, IAwardRepository awardRepository, int userID)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    return planRepo.CreatePlan(awardRepository, this, CompanyId, userID);
                }
                if (this.IsProposed)
                {
                    awardRepository.CreateVestingSchedules(this.Id, userID, "PPLAN");
                }
                return planRepo.UpdatePlan(this, CompanyId);
            }
            var result = Validate();
            if (result.IsValid)
            {
                var saveResult = Save(planRepo, awardRepository, userID);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        /// <summary>
        /// Deletes a plan and records the user who did. This will fail if there are any linked grants/awards to this plan.
        /// </summary>
        /// <param name="planRepo"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult Delete(IPlanRepository planRepo, int userId)
        {
            // disabling this so you CAN delete plans with stuff attached. This will kill a lot of data...
            if (LinkedAwardTypes.Any())
            {
                throw new InvalidOperationException("Cannot delete a plan with assigned grants/awards");
            }
            var result = IsProposed
                ? planRepo.DeleteProposedPlan(Id, CompanyId, userId)
                : planRepo.DeletePlan(Id, CompanyId, userId);
            return result;
        }

        [Transaction]
        public ValidationResult Validate()
        {
            CorrectNamingLevel();

            var validator = new StockIncentivePlanValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Trace]
        private void CorrectNamingLevel()
        {
            GrantNumberLevel = GrantNamingRules.Any(x => x.NextNumber > 0) ? GrantNumberLevel.OptionType : GrantNumberLevel.Plan;
            GrantNumberPrefixLevel = GrantNamingRules.Any(x => !string.IsNullOrEmpty(x.Prefix)) ? GrantNumberLevel.OptionType : GrantNumberLevel.Plan;
            GrantNumberSuffixLevel = GrantNamingRules.Any(x => !string.IsNullOrEmpty(x.Suffix)) ? GrantNumberLevel.OptionType : GrantNumberLevel.Plan;
        }
    }
}
