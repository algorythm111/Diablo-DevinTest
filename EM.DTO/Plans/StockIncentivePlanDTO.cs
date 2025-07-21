using EM.DTO.Awards;
using EM.DTO.Plans.Enums;
using EM.DTO.Securities;
using EM.DTO.Taxes;
using System;
using System.Collections.Generic;

namespace EM.DTO.Plans
{
    public class StockIncentivePlanDTO
    {
        public int Id { get; set; }

        public bool IsProposed { get; set; }
        public int CompanyId { get; set; }
        public string PlanName { get; set; }
        public string ClientPlanName { get; set; }
        public string PlanCurrency { get; set; }
        public int PlanExpirationYears { get; set; }
        public decimal CurrentReserveShares { get; set; }
        public SecurityDTO Security { get; set; }
        public VestingTemplateDTO AssumedVestingTemplate { get; set; } = new VestingTemplateDTO();
        public DateTime EffectiveDate { get; set; }
        public string PricingModel { get; set; } // enum
        public bool UseDividendsInPricing { get; set; }
        public string PreAdoptionExpenseAllocation { get; set; } // enum
        public string PostAdoptionExpenseAllocationNonPerformanceAwards { get; set; } // enum
        public string PostAdoptionExpenseAllocationPerformanceAwards { get; set; } // enum
        public string GrantLifeModel { get; set; } // enum
        public string StraightLineExpensingMethod { get; set; } // enum
        public string GrantNumberLevel { get; set; } // enum
        public string GrantNumberPrefixLevel { get; set; } // enum
        public string GrantNumberSuffixLevel { get; set; } // enum
        public string PlanLevelGrantPrefix { get; set; }
        public long PlanLevelNextGrantNumber { get; set; }
        public string PlanlevelGrantSuffix { get; set; }
        public bool CalculateVolatilityDynamically { get; set; }
        public decimal? VolatilityLookbackYears { get; set; }
        public string CompanyPlanId { get; set; }
        public string ComputeFairValueForPerformanceAwardsAsOf { get; set; } // enum
        public string AmortizeExpenseAsOf { get; set; } // enum
        public bool ApprovedByShareholders { get; set; }
        public string GrantDateMarketPriceType { get; set; } // enum
        public string DefaultGrantActionSetup { get; set; } // enum
        public bool ParticipateInEarnings { get; set; }
        public string TickerSymbol { get; set; }
        public string WhenToApplyDefaultRSTaxPaymentMethod { get; set; } // enum
        public ReleaseTermDTO ReleaseTerm { get; set; }
        public bool UseSalePriceToCalcTaxableCompForSellAll { get; set; }
        public bool UseSalePriceToCalcTaxableCompForSellToCover { get; set; }
        public bool TerminationShouldAccelerateVesting { get; set; }
        public int TerminationAccelerationYears { get; set; }
        public int SequenceNumber { get; set; }
        public TaxElectionTextDTO TaxElectionText { get; set; }
        public List<string> LinkedAwardTypes { get; set; } // enum
        public string ExercisePackage { get; set; }
        public int SharePrecision { get; set; }
        public string PiuVestingType { get; set; }
        public string PiuDistributionMethod { get; set; }
        public bool PiuWithholdDistAtPayout { get; set; }
        public bool PiuReq100PctVesting { get; set; }
        public string PiuCashDistAccountingType { get; set; } // enum
        public string PiuCashDistAccountingMethod { get; set; } // enum
        public string PiuStockDistAccountingType { get; set; } // enum
        public string PiuStockDistAccountingMethod { get; set; } // enum
        public bool PiuIncludeRepurchaseInReserveSharesCalculations { get; set; }
        public bool UseCalculateVolatilityDynamic { get; set; }
        public bool CashExercisePermitted { get; set; }
        public bool VestingOccurs { get; set; }
        public bool VestingAccelerates { get; set; }
        public decimal? AccelerationPercent { get; set; }
        public decimal? AssumedGrantPrice { get; set; }
        public bool EnablePiu { get; set; }
        public bool EnableMergingAndAcquisation { get; set; }
        public bool EnableResidualCarryForward { get; set; }
        public List<ReserveSharesDTO> ReserveShares { get; set; }
        public List<ReserveSharesParameterDTO> ReserveSharesParameters { get; set; }
        public List<GrantNamingRuleDTO> GrantNamingRules { get; set; }
        public List<PlanProvisionDTO> PlanProvisions { get; set; }
        public List<FairMarketValueDefinitionDTO> FairMarketValueDefinitions { get; set; }
        public List<RoundingRuleDefinitionDTO> RoundingRuleDefinitions { get; set; }
        public List<TaxPaymentConfigurationDTO> TaxPaymentConfigurations { get; set; }
        public List<DividendEquivalentConfigurationDTO> DividendEquivalentConfigurations { get; set; }
        public List<AwardTerminationConfigurationDTO> TerminationConfigurations { get; set; }
        public List<ExercisePaymentShareElectionConfigurationDTO> ExercisePaymentShareElections { get; set; }

        public bool EnhancedAccountingFeatureEnabled { get; set; }
        public CancellationExpenseTreatment? CancellationExpenseTreatment { get; set; }

        public StockIncentivePlanDTO()
        {
            ReleaseTerm = new ReleaseTermDTO();
            TaxElectionText = new TaxElectionTextDTO();
            LinkedAwardTypes = new List<string>();
            ReserveShares = new List<ReserveSharesDTO>();
            ReserveSharesParameters = new List<ReserveSharesParameterDTO>();
            GrantNamingRules = new List<GrantNamingRuleDTO>();
            PlanProvisions = new List<PlanProvisionDTO>();
            FairMarketValueDefinitions = new List<FairMarketValueDefinitionDTO>();
            RoundingRuleDefinitions = new List<RoundingRuleDefinitionDTO>();
            TaxPaymentConfigurations = new List<TaxPaymentConfigurationDTO>();
            DividendEquivalentConfigurations = new List<DividendEquivalentConfigurationDTO>();
            TerminationConfigurations = new List<AwardTerminationConfigurationDTO>();
            ExercisePaymentShareElections = new List<ExercisePaymentShareElectionConfigurationDTO>();
        }
    }
}
