using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Users;
using EM.DTO.Awards;
using EquityHolderOption = EM.BusinessLogic.Awards.EquityHolderOption;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAwardRepository : IFieldLevelRestrictionFilter
    {
        void VoidPendingGrants(int companyId, int equityHolderId, int userId); // used for terms
        void ForfeitOptions(int equityHolderId, DateTime terminationDate, int userId); // used for terms
        void ForfeitAwards(int companyId, int equityHolderId, DateTime terminationDate); // used for terms
        void ConvertActiveISOs(int equityHolderId, DateTime asOfDate);
        int GetActiveISOs(int equityHolderId);
        int GetExpiringOptionsCount(int companyId, DateTime searchStart, DateTime searchEnd);
        int GetVestingAwardsCount(int companyId, DateTime searchStart, DateTime searchEnd);
        List<IStockOption> GetAllStockOptions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, string sortColumn = "Id", bool sortDescending = false);
        int CountAllOptions(int userId, int companyId, Dictionary<string, List<string>> filters);
        List<IRestrictedAward> GetAllRestrictedAwards(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, string sortColumn = "Id", bool sortDescending = false);
        int CountAllRestrictedAwards(int userId, int companyId, Dictionary<string, List<string>> filters);
        List<IRestrictedAward> GetRestrictedAwards(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        IRestrictedAward GetRestrictedAward(int companyId, int awardId);
        IRestrictedAward GetPerformanceAward(int companyId, int awardId);
        List<IPerformanceRestrictedAward> GetPerformanceRestrictedAwards(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        IPerformanceRestrictedAward GetPerformanceRestrictedAward(int companyId, int awardId);
        ISaveResult UpdateDatePerformanceFactorApplied(BasicVestingSegment vestingSegment, int userId);
        decimal GetOptionsSharesOutstandingOnDate(int companyId, decimal awardId, DateTime asOfDate);
        decimal GetAwardSharesOutstandingOnDate(int companyId, decimal awardId, DateTime asOfDate);
        List<IStockOption> GetStockOptionsForEquityHolder(int companyId, int equityHolderId);
        List<MobilityTaxItem> GetMobilityTaxItems(int grantId, int mobilitySetting, bool isOptionGrant);
        List<IStockOption> GetStockOptions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        IStockOption GetStockOption(int companyId, int awardId);
        List<IPerformanceStockOption> GetPerformanceStockOptions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        List<IPerformanceStockOption> GetPerformanceStockOptionVestedEvents(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int CountPerformanceStockOptionVestedEvents(int companyId, Dictionary<string, List<string>> filters = null);
        IPerformanceStockOption GetPerformanceStockOption(int companyId, int awardId);
        int CountOptions(int companyId, Dictionary<string, List<string>> filters = null, bool useFilterCount = false);
        int CountPerformanceOptions(int companyId, Dictionary<string, List<string>> filters = null, bool useFilterCount = false);
        int CountRestrictedAwards(int companyId, Dictionary<string, List<string>> filters = null, bool useFilterCount = false);
        int CountPerformanceRestrictedAwards(int companyId, Dictionary<string, List<string>> filters = null, bool useFilterCount = false);
        ISaveResult CreateStockOption(int companyId, int userId, IStockOption model);
        ISaveResult UpdateStockOption(int companyId, int userId, IStockOption model);
        ISaveResult DeleteStockOption(int companyId, int awardId, int userId = 0);
        IAwardCancelResult CancelStockOption(int companyId, int awardId, int userId, DateTime cancelDate, decimal shareBalance);
        IAwardCancelResult CancelStockOption(int companyId, int awardId, int userId, Cancellation cancellation);
        List<StockOptionCancellation> GetStockOptionCancellationDetails(int companyId, int awardId);
        ISaveResult CreatePerformanceStockOption(int companyId, int userId, IPerformanceStockOption model);
        ISaveResult UpdatePerformanceStockOption(int companyId, int userId, IPerformanceStockOption model);
        ISaveResult DeletePerformanceStockOption(int companyId, int awardId);
        ISaveResult CreateRestrictedAward(int companyId, int userId, IRestrictedAward model);
        ISaveResult UpdateRestrictedAward(int companyId, int userId, IRestrictedAward model);
        ISaveResult DeleteRestrictedAward(int companyId, int awardId);
        IAwardCancelResult CancelRestrictedAward(int companyId, int awardId, int roleId, int userId, DateTime cancelDate, decimal sharesToCancel, decimal shareBalance);
        IAwardCancelResult CancelRestrictedAward(int companyId, int awardId, int roleId, int userId, Cancellation cancellation);
        ISaveResult UpdateAwardCancellationDetails(int id, BasicCancellation basicCancellation, int userId);
        ISaveResult UpdateOptionCancellationDetails(int id, BasicCancellation basicCancellation, int userId);
        List<RestrictedAwardCancellation> GetRestrictedAwardCancellationDetails(int companyId, int awardId);
        ISaveResult CreatePerformanceRestrictedAward(int companyId, int userId, IPerformanceRestrictedAward model);
        ISaveResult UpdatePerformanceRestrictedAward(int companyId, int userId, IPerformanceRestrictedAward model);
        ISaveResult DeletePerformanceRestrictedAward(int companyId, int awardId);
        void UnwindModification(int awardId, string awardTableCode);
        void DeleteDivPayment(int companyId, int awardId);
        string ISO422AutoAdjustment(int awardId, int companyId, int userId, int equityHolderId = 0);
        string ISO422Adjustment(int awardId, int companyId, int userId);
        string ManualISO422Adjustment(int awardId, int companyId, int userId);
        void LinkModifiedStockOption(int originalAwardId, string originalAwardType, int newAwardId, DateTime modificationDate);
        void LinkModifiedRestrictedAward(int originalAwardId, string originalAwardType, int newAwardId, DateTime modificationDate);
        void CreateVestingSchedules(int awardId, int userId, string targetCode);
        void CreateOptionPerformanceSchedules(int awardId, int userId, decimal minPossibleMultiplier, decimal maxPossibleMultiplier, int performanceScheduleId);
        void CreateRestrictedAwardPerformanceSchedules(int awardId, int userId, decimal minPossibleMultiplier, decimal maxPossibleMultiplier, string metricName);
        void CreateOptionBankingSchedule(int awardId, int userId);
        void CreateRestrictedAwardBankingSchedule(int awardId, int userId);
        void UpdateHybridAwardBankingSchedule(int awardId, int userId);
        void UpdateOptionFairValueOverride(int companyId, int userId, int awardId, OptionFairValueOverride optionOverride);
        void UpdateOptionExpenseOverride(int companyId, int userId, int awardId, ExpenseOverride expOverride);
        void UpdateOptionForfeitureOverride(int companyId, int userId, int awardId, ForfeitureRateOverride forfOverride);
        void UpdateOptionServicePeriodOverride(int companyId, int userId, int awardId, ServicePeriodOverride spoOverride, bool isNewTransfer = false);
        void UpdateRSFairValueOverride(int companyId, int userId, int awardId, AwardFairValueOverride awardOverride);
        void UpdateRSExpenseOverride(int companyId, int userId, int awardId, ExpenseOverride expOverride);
        void UpdateRSForfeitureOverride(int companyId, int userId, int awardId, ForfeitureRateOverride forfOverride);
        void UpdateRSServicePeriodOverride(int companyId, int userId, int awardId, ServicePeriodOverride spoOverride, bool isNewTransfer = false);
        void DeleteOptionFairValueOverride(int overrideId, int companyId);
        void DeleteOptionExpenseOverride(int awardId, DateTime? asOfDate, int companyId);
        void DeleteOptionForfeitureOverride(int overrideId, int companyId);
        void DeleteOptionServicePeriodOverride(int overrideId, int companyId);
        void DeleteRSFairValueOverride(int overrideId, int companyId);
        void DeleteRSExpenseOverride(int awardId, DateTime? asOfDate, int companyId);
        void DeleteRSForfeitureOverride(int overrideId, int companyId);
        void DeleteRSServicePeriodOverride(int overrideId, int companyId);

        ISaveResult UpdatePerformanceFactor(int awardId, decimal? minimumPerformanceFactor, decimal? maximumPerformanceFactor, int userId);

        AwardOptions GetAwardOptions(int companyId);
        List<ISODisqualifyingDisposition> GetISODisqualifyingDispositions(int companyId, int grantId);
        List<DividendEquivalent> GetDividendEquivalents(int companyId, int awardId);
        IEnumerable<DividendEquivalentCashAccrued> GetDividendEquivalentsCashAccrued(int companyId, int awardId);
        PerformanceFactorCash GetPerformanceFactorCash(decimal performanceFactor, decimal targetCash);
        string GetNextGrantNumber(int planId, AwardType awardType, int userId, int companyId);
        string GetTransferNextGrantNumber(int planId, AwardType awardType, int userId, int companyId);
        ISaveResult DeleteISODisqualifyingDisposition(int isoddid);
        ISaveResult CreateISODisqualifyingDisposition(int companyId, int awardId, int userId, ISODisqualifyingDisposition isodd);
        ISaveResult UpdateISODisqualifyingDisposition(int companyId, int userId, ISODisqualifyingDisposition isodd);
        ISaveResult DeletePerformanceCycleParameter(int companyId, int performanceCycleId);
        ISaveResult SavePerformanceCycleParameter(PerformanceCycleParameter performanceCycleParameter, int companyId, int userId, bool createNew);
        List<PerformanceCycleParameter> GetPerformanceCycleParameters(int companyId);
        List<PerformanceMetricSegment> GetHybridMetrices(int companyId);
        PerformanceCycleParameter GetPerformanceCycleParameter(int companyId, int performanceScheduleId);
        Dictionary<int, string> GetStockOptionPlansForCycle(int companyId);
        ISaveResult ActivatePendingGrant(int awardId, int companyId, int userId, bool validationRequired = false);
        ISaveResult ActivateAllPendingGrant(int companyId, int userId);
        ISaveResult ActivatePendingRS(int awardId, int companyId, int userId, bool validationRequired = false);
        ISaveResult[] ActivatePendingRsAwards(IEnumerable<int> awardIds, int companyId, int userId);
        ISaveResult ActivateAllPendingRS(int companyId, int userId);
        ISaveResult ModifyVestingSchedule(VestingSchedule vestingSchedule, int companyId, int userId);
        ISaveResult CreateNewVestingSchedules(VestingSchedule vestingSchedule, int companyId, int userId, int roleId);
        ISaveResult DeleteVestingSchedule(int vestingScheduleId, DateTime asOf, int userId);
        Dictionary<string, string> GetModificationLinks(int awardId, string awardType);

        List<VestingTemplate> GetVestingTemplates(int companyId);
        ISaveResult DeleteVestingTemplate(int vestingTemplateId, int companyId);
        VestingTemplateOption GetVestingTemplateOptions();
        ISaveResult SaveVestingTemplate(VestingTemplate vestingTemplate, int companyId, int userId, int roleId, bool recalculate);
        VestingTemplate GetVestingTemplateDetail(int companyId, int vestingTemplateId);

        List<ProcessedBankingEvent> GetProcessedBankingCycles(int companyId);
        ISaveBankingResetResult ResetPerformanceBankingEvent(int companyId, int userId, List<ProcessedBankingEvent> processedBankingEvents);
        List<ProcessedPerformanceTrueUpEvent> GetProcessedTrueUpEvents(int companyId);
        ISaveResult ResetTrueUpEvent(int companyId, int userId, List<int> vestingScheduleIds);

        ISaveResult ResetPnqVestedEvents(int companyId, int userId, List<int> pnqIds);

        //decimal GetIsoGrantPrice(EquityHolder equityHolder, int planId, int companyId, DateTime asOfDate, decimal isoGrantPrice);
        decimal GetMarketPrice(int planId, DateTime asOfDate, string priceType = "LASTKNOWNGOOD");
        decimal GetIsoGrantPrice(EquityHolder equityHolder, decimal grantPrice, decimal marketPrice);

        List<IAward> AwardAndOptionsList(int userId, int companyId, int pageSize, int grantsLoaded, int awardsLoaded,
            Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn = "Id", bool sortDescending = false,
            bool loadAll = false);


        decimal GetExerciseableShares(int awardId, DateTime asOfDate);

        decimal GetAvailableSharesToCancelForAwards(int awardId, DateTime cancellationDate);

        IRestrictedAward GetRestrictedAwardForCancellation(int companyId, int awardId, DateTime cancellationDate);
        IRestrictedAward GetPerformanceRestrictedAwardForCancellation(int companyId, int awardId, DateTime cancellationDate);

        bool VerifyAndUpdateVestingSchedule(int grantId, int userId, VestGrantType vestGrantType);
        string DetermineBankingOrMultiplier(int perfAwardTypeId, string grantType, bool autoGenerated);
        List<EquityHolderOption> GetEquityHolderOptions(int equityHolderId);
        List<EquityHolderRSGrant> GetEquityHolderRSGrants(int equityHolderId);

        ISaveResult DeleteAwardCancellation(int id, int cancellationId, int userId);
        ISaveResult DeleteOptionCancellation(int id, int cancellationId);
        void SetRestrictionPredicate(int userId, int companyId);
        List<VestingSchedule> GetVestingSchedulesById(int scheduleId);
        decimal GetNextTransactionId();
        decimal GetTransactionIdFromGrantId(decimal grantId, int companyId);
        List<ChildGrantResponseDTO> GetCreatedChildGrantNumbers(ChildGrantNumberDTO data);
        List<PerformanceCycleSegment> GetPerformanceCycleSegments(int awardId, bool isOption, AwardType awardType, bool IsHybridModel = false);
        List<IAward> GetAwardListFromTransactionId(decimal transactionId, int companyId, decimal grantId = 0);
        ISaveResult DeleteAwardCancellationByTranId(int id, decimal CancTranNumber, int userId);
        ISaveResult DeleteTransferRecord(decimal transferId, int companyId);
        ISaveResult DeleteOptionCancellationByTranId(int id, decimal CancTranNumber, int userId);
        ISaveResult DeleteVestSegmentAtTrancheLevel(decimal transferId);
        ISaveResult DeleteHybridSchedules(int performanceScheduleId);
        bool IsChildGrant(int awardId, decimal companyId);
        TransferData GetTransferDataOfChild(int awardId, decimal companyId);
    }
}
