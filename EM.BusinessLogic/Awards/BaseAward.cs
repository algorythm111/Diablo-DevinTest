using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.DTO.Plans.Enums;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace EM.BusinessLogic.Awards
{
    public abstract class BaseAward : BaseEntity, IAward
    {
        public int GrantIdModified { get; set; }
        public string GrantTypeModified { get; set; }
        public abstract AwardType AwardType { get; }
        public GrantStatus GrantStatus { get; set; }
        public string AwardNumber { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public int CompanyId { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public bool PlanStraightLineExpensingMethod { get; set; }

        public int VestingScheduleId { get; set; }
        public int VestingTemplateId { get; set; }
        public string VestingTemplateName { get; set; }
        public string AwardComment { get; set; }
        public string StockExchangeCurrency { get; set; }
        public string TickerSymbol { get; set; }
        public EmployeeAwardAccountingMethod EmployeeAwardAccountingMethod { get; set; }
        public DateTime AccountingCreateDate { get; set; }
        public DateTime? RetirementEligibilityDate { get; set; }
        public DateTime? TaxationREDate { get; set; }
        public DateTime SystemEntryDate { get; set; }
        public List<string> AwardLabels { get; set; }
        public GrantActionSetup GrantActionSetup { get; set; }
        public GrantActionStatus GrantActionStatus { get; set; }
        public string GrantActionStatusChangedBy { get; set; }
        public string GrantActionStatusChangedByName { get; set; }
        public DateTime? GrantActionStatusChangedByDate { get; set; }
        public DateTime? GrantActionDate { get; set; }
        public string GrantPackageCode { get; set; }
        public SpecialInstructions SpecialInstructions { get; set; }
        public ExpenseStartType ExpenseStartType { get; set; }
        public DateTime GrantDate { get; set; }
        public DateTime VestingStartDate { get; set; }
        public DateTime? VestingStopDate { get; set; }
        public PlanProvisionOverride PlanProvisionOverride { get; set; }
        public List<TerminationOverride> TerminationOverrides { get; set; } = new List<TerminationOverride>();
        public TerminationDetail TerminationDetail { get; set; }
        public List<ExpenseOverride> ExpenseOverrides { get; set; }
        public List<ForfeitureRateOverride> ForfeitureRateOverrides { get; set; }
        public List<ServicePeriodOverride> ServicePeriodOverrides { get; set; }
        public AwardSuspensionType AwardSuspensionType { get; set; } // Suspension is possible for ALL award types, not just RS. our system doesn't support this yet.
        public DateTime? SuspenseEffectiveDate { get; set; }
        public DateTime? SuspenseReleaseDate { get; set; }
        public int? LinkedCancelledGrantId { get; set; }
        public int? LinkedReGrantId { get; set; }
        public string LinkedCancelledGrant { get; set; }
        public string LinkedRegrant { get; set; }
        public decimal ShareBalance { get; set; }
        public decimal? TransferIn { get; set; }
        public decimal? TransferOut { get; set; }
        public decimal CancelledShares { get; set; }
        public bool VisibleToParticipant { get; set; }
        public List<VestingSchedule> VestingSchedules { get; set; }
        public bool IsGrantActionStatusAccepted => GrantActionStatus == GrantActionStatus.Accepted;
        public decimal? SharesVested { get; set; }
        public TransferData TransferData { get; set; }
        public string Prefix { get; set; }
        public bool ShowPrefix => !string.IsNullOrEmpty(Prefix);
        public string Suffix { get; set; }
        public bool ShowSuffix => !string.IsNullOrEmpty(Suffix);
        public string GrantNumberWithPrefixAndSuffix => $"{Prefix?.Trim()}{AwardNumber}{Suffix?.Trim()}";

        public BrokerData BrokerData { get; set; }
        public List<GeneralCodes> GrantCodes { get; set; }
        public List<GeneralCodes> ConnectorKeyValues { get; set; }
        public bool TaxationRetirementEligible { get; set; }
        public bool HasLongSharesLots { get; set; }
        public long? RuleUid { get; set; }
        public long? TaxationRuleUid { get; set; }
        public string RetirementEligibilityRuleName { get; set; }
        public string TaxationRetirementEligibilityRuleName { get; set; }
        public IList<GrantAttributeMappingResult> GrantAttributes { get; set; }
        public string TaxGroup { get; set; }
        public CancellationExpenseTreatment? CancellationExpenseTreatment { get; set; }
        public string CustomExpensingDateFlag { get; set; }

        public abstract void Forfeit();
        public abstract void Transfer();
        public abstract ISaveResult Delete(IAwardRepository repo, int companyId, int userId);
        public abstract ValidationResult Validate(IAwardValidationRepository repo);
        [NotMapped]
        public bool IsPerformanceHybridEnabled { get; set; }
        public ForfeitureMethod ForfeitureMethod { get; set; }
        public decimal? VestedUnreleased { get; set; }
        public bool UseCustomExpensingDate { get; set; }
        public List<CustomExpensingDates> CustomExpensingDates { get; set; }

        public bool DoNotExpense { get; set; }
        public string ExpenseAllocation { get; set; }
        public string StraightLineExpensingMethod { get; set; }
        public bool MobilityEnabled { get; set; }
        public int MobilitySetting { get; set; }
        public IList<MobilityTaxItem> MobilityTaxItems { get; set; }
        public bool GrantHasTerminationWithProration { get; set; }

        public bool EnableMergingAndAcquisation { get; set; }        
        protected BaseAward()
        {
            EquityHolder = new EquityHolder();
            AwardLabels = new List<string>();
            PlanProvisionOverride = new PlanProvisionOverride();
            ExpenseOverrides = new List<ExpenseOverride>();
            ForfeitureRateOverrides = new List<ForfeitureRateOverride>();
            ServicePeriodOverrides = new List<ServicePeriodOverride>();
            VestingSchedules = new List<VestingSchedule>();
            GrantAttributes = new List<GrantAttributeMappingResult>();
            CustomExpensingDates = new List<CustomExpensingDates>();
            MobilityTaxItems = new List<MobilityTaxItem>();
        }


        [Trace]
        protected void LoadPlanTerminationSettings(IPlanRepository planRepo)
        {
            var terms = planRepo.GetPlanTerminationConfigurations(PlanId, CompanyId);
            var awardType = AwardType;
            if (AwardType == AwardType.PSUM || AwardType == AwardType.PSUB)
            {
                awardType = AwardType.PSU;
            }
            if (AwardType == AwardType.CPSUM || AwardType == AwardType.CPSUB)
            {
                awardType = AwardType.CPSU;
            }
            if (AwardType == AwardType.PSSM || AwardType == AwardType.PSSB)
            {
                awardType = AwardType.PSS;
            }
            PlanProvisionOverride.TerminationOverrides =
                terms.Where(x => x.AwardType == awardType)
                    .Select(x => x.TerminationConfigurations)
                    .FirstOrDefault() ?? new List<TerminationConfiguration>();

        }

    }
}
