using EM.DTO.Equityholders;
using EM.DTO.GrantAttribute;
using EM.DTO.Plans.Enums;
using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class BaseAwardDTO
    {
        public int Id { get; set; }
        public int GrantIdModified { get; set; }
        public string GrantTypeModified { get; set; }
        public virtual string AwardType { get; set; } // enum
        public string AwardNumber { get; set; }
        public string GrantStatus { get; set; } // enum
        public EquityHolderDTO EquityHolder { get; set; }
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
        public string EmployeeAwardAccountingMethod { get; set; } // enum
        public DateTime AccountingCreateDate { get; set; }
        public DateTime? RetirementEligibilityDate { get; set; }
        public DateTime? TaxationREDate { get; set; }
        public DateTime SystemEntryDate { get; set; }
        public List<string> AwardLabels { get; set; }
        public string GrantActionSetup { get; set; } // enum
        public string GrantActionStatus { get; set; } // enum
        public string GrantActionStatusChangedBy { get; set; }
        public string GrantActionStatusChangedByName { get; set; }
        public DateTime? GrantActionStatusChangedByDate { get; set; }
        public DateTime? GrantActionDate { get; set; }
        public string GrantPackageCode { get; set; }
        public string SpecialInstructions { get; set; } // enum
        public string ExpenseStartType { get; set; } // enum
        public DateTime GrantDate { get; set; }
        public DateTime VestingStartDate { get; set; }
        public DateTime? VestingStopDate { get; set; }
        public PlanProvisionOverrideDTO PlanProvisionOverride { get; set; }
        public List<TerminationOverrideDTO> TerminationOverrides { get; set; } = new List<TerminationOverrideDTO>();
        public TerminationDetailDTO TerminationDetail { get; set; }
        public List<ExpenseOverrideDTO> ExpenseOverrides { get; set; }
        public List<ForfeitureRateOverrideDTO> ForfeitureRateOverrides { get; set; }
        public List<ServicePeriodOverrideDTO> ServicePeriodOverrides { get; set; }
        public string AwardSuspensionType { get; set; } // enum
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
        public List<VestingScheduleDTO> VestingSchedules { get; set; }
        public string ValidationMessage { get; set; }
        public bool IsGrantActionStatusAccepted { get; set; }
        public decimal? SharesVested { get; set; }

        public string Prefix { get; set; }
        public bool ShowPrefix { get; set; }
        public string Suffix { get; set; }
        public bool ShowSuffix { get; set; }
        public string GrantNumberWithPrefixAndSuffix { get; set; }
        public bool? Is10b51Eligible { get; set; }
        public bool CanCreateLot { get; set; }
        public TransferDataDTO TransferData { get; set; }
        public BrokerDataDTO BrokerData { get; set; }
        public List<GeneralCodesDTO> GrantCodes { get; set; }
        public List<GeneralCodesDTO> ConnectorKeyValues { get; set; }

        public bool HasLongSharesLots { get; set; }
        public decimal? ISO422ID { get; set; }
        public bool TaxationRetirementEligible { get; set; }
        public long? RuleUid { get; set; }
        public long? TaxationRuleUid { get; set; }
        public string RetirementEligibilityRuleName { get; set; }
        public string TaxationRetirementEligibilityRuleName { get; set; }
        public IList<GrantAttributeMappingDto> GrantAttributes { get; set; }
        public string TaxGroup { get; set; }
        public CancellationExpenseTreatment? CancellationExpenseTreatment { get; set; }
        public bool IsPerformanceHybridEnabled { get; set; }
        public string ForfeitureMethod { get; set; }
        public bool UseCustomExpensingDate { get; set; }
        public List<CustomExpensingDateDTO> CustomExpensingDates { get; set; }
        public bool DoNotExpense { get; set; }
        public string ExpenseAllocation { get; set; }
        public string StraightLineExpensingMethod { get; set; }
        public bool MobilityEnabled { get; set; }
        public int MobilitySetting { get; set; }
        public bool GrantHasTerminationWithProration { get; set; }
        public IList<MobilityTaxItemDTO> MobilityTaxItems { get; set; }
        public bool EnableMergingAndAcquisation { get; set; }

        public BaseAwardDTO()
        {
            EquityHolder = new EquityHolderDTO();
            PlanProvisionOverride = new PlanProvisionOverrideDTO();
            ExpenseOverrides = new List<ExpenseOverrideDTO>();
            ForfeitureRateOverrides = new List<ForfeitureRateOverrideDTO>();
            ServicePeriodOverrides = new List<ServicePeriodOverrideDTO>();
            VestingSchedules = new List<VestingScheduleDTO>();
            GrantAttributes = new List<GrantAttributeMappingDto>();
            CustomExpensingDates = new List<CustomExpensingDateDTO>();
            MobilityTaxItems = new List<MobilityTaxItemDTO>();
        }
    }
}
