using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Enums;
using EM.DTO.Plans.Enums;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Awards
{
    public interface IAward
    {
        int Id { get; set; }
        int GrantIdModified { get; set; }
        string GrantTypeModified { get; set; }
        AwardType AwardType { get; }
        GrantStatus GrantStatus { get; set; }
        string AwardNumber { get; set; }
        EquityHolder EquityHolder { get; set; }
        int CompanyId { get; set; }
        int PlanId { get; set; }
        string PlanName { get; set; }
        bool PlanStraightLineExpensingMethod { get; set; }
        int VestingScheduleId { get; set; }
        int VestingTemplateId { get; set; }
        string VestingTemplateName { get; set; }
        string AwardComment { get; set; }
        string StockExchangeCurrency { get; set; }
        string TickerSymbol { get; set; }

        /// <summary>
        /// Fixed or Variable.
        /// Fixed = take value of award and divide by service period (vesting period) for expense purposes
        /// Variable = take value of award and divide by shares vesting in a particular period for expense purposes. Minimum expense must be based on minimum shares vesting.
        /// </summary>
        EmployeeAwardAccountingMethod EmployeeAwardAccountingMethod { get; set; }
        /// <summary>
        /// Date we begin expensing
        /// </summary>
        DateTime AccountingCreateDate { get; set; }

        DateTime? RetirementEligibilityDate { get; set; }
        DateTime? TaxationREDate { get; set; }
        long? RuleUid { get; set; }
        long? TaxationRuleUid { get; set; }
        DateTime SystemEntryDate { get; set; }
        List<string> AwardLabels { get; set; }
        GrantActionSetup GrantActionSetup { get; set; }
        GrantActionStatus GrantActionStatus { get; set; }
        string GrantActionStatusChangedBy { get; set; }
        string GrantActionStatusChangedByName { get; set; }
        DateTime? GrantActionStatusChangedByDate { get; set; }
        DateTime? GrantActionDate { get; set; }
        string GrantPackageCode { get; set; }
        SpecialInstructions SpecialInstructions { get; set; }
        ExpenseStartType ExpenseStartType { get; set; }
        DateTime GrantDate { get; set; }
        DateTime VestingStartDate { get; set; }
        DateTime? VestingStopDate { get; set; }
        PlanProvisionOverride PlanProvisionOverride { get; set; }
        List<TerminationOverride> TerminationOverrides { get; set; }
        TerminationDetail TerminationDetail { get; set; }
        List<ExpenseOverride> ExpenseOverrides { get; set; }
        List<ForfeitureRateOverride> ForfeitureRateOverrides { get; set; }
        List<ServicePeriodOverride> ServicePeriodOverrides { get; set; }
        AwardSuspensionType AwardSuspensionType { get; set; } // Suspension is possible for ALL award types, not just RS. our system doesn't support this yet.
        DateTime? SuspenseEffectiveDate { get; set; }
        DateTime? SuspenseReleaseDate { get; set; }
        int? LinkedCancelledGrantId { get; set; }
        int? LinkedReGrantId { get; set; }
        string LinkedCancelledGrant { get; set; }
        string LinkedRegrant { get; set; }
        decimal ShareBalance { get; set; }
        decimal? VestedUnreleased { get; set; }
        decimal? TransferIn { get; set; }
        decimal? TransferOut { get; set; }
        decimal CancelledShares { get; set; }
        bool VisibleToParticipant { get; set; }
        List<VestingSchedule> VestingSchedules { get; set; }
        decimal? SharesVested { get; set; }

        string Prefix { get; set; }
        bool ShowPrefix { get; }
        string Suffix { get; set; }
        bool ShowSuffix { get; }
        string GrantNumberWithPrefixAndSuffix { get; }

        BrokerData BrokerData { get; set; }
        List<GeneralCodes> GrantCodes { get; set; }
        List<GeneralCodes> ConnectorKeyValues { get; set; }
        bool HasLongSharesLots { get; set; }
        bool TaxationRetirementEligible { get; set; }
        string RetirementEligibilityRuleName { get; set; }
        string TaxationRetirementEligibilityRuleName { get; set; }
        IList<GrantAttributeMappingResult> GrantAttributes { get; set; }

        void Forfeit();
        void Transfer();
        ISaveResult Delete(IAwardRepository repo, int companyId, int userId);
        TransferData TransferData { get; set; }
        string TaxGroup { get; set; }

        CancellationExpenseTreatment? CancellationExpenseTreatment { get; set; }
        bool IsPerformanceHybridEnabled { get; set; }
        ForfeitureMethod ForfeitureMethod { get; set; }
        bool UseCustomExpensingDate { get; set; }
        List<CustomExpensingDates> CustomExpensingDates { get; set; }

        bool DoNotExpense { get; set; }
        string ExpenseAllocation { get; set; }
        string StraightLineExpensingMethod { get; set; }

        bool MobilityEnabled { get; set; }
        int MobilitySetting { get; set; }
        IList<MobilityTaxItem> MobilityTaxItems { get; set; }

        bool GrantHasTerminationWithProration { get; set; }
        bool EnableMergingAndAcquisation { get; set; }
    }
}
