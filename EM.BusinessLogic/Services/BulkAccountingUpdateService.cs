using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Translators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with bulk accounting update business operation.
    /// </summary>
    public class BulkAccountingUpdateService : IBulkAccountingUpdateService
    {
        private readonly IBulkAccountingUpdateRepository _bulkAccountingUpdateRepository;
        private readonly IExpenseOverrideRepository _expenseOverrideRepository;
        private readonly IGrantCancellationRepository _grantCancellationRepo;
        private readonly IServicePeriodOverrideRepository _servicePeriodOverrideRepository;
        private readonly IGrantRepository _grantRepository;
        private readonly IForfeitureRateOverrideRepository _forfeitureRateOverrideRepository;
        private readonly IFairValueOverrideRepository _fairValueOverrideRepository;
        private readonly IAwardEnumTranslator _awardEnumTranslator;
        private readonly IFeatureRepository _featureRepository;

        public BulkAccountingUpdateService(IBulkAccountingUpdateRepository bulkAccountingUpdateRepository, IExpenseOverrideRepository expenseOverrideRepository, IGrantCancellationRepository grantCancellationRepo, IForfeitureRateOverrideRepository forfeitureRateOverrideRepository, IServicePeriodOverrideRepository servicePeriodOverrideRepository, IGrantRepository grantRepository, IFairValueOverrideRepository fairValueOverrideRepository, IAwardEnumTranslator awardEnumTranslator, IFeatureRepository featureRepository)
        {
            _bulkAccountingUpdateRepository = bulkAccountingUpdateRepository;
            _expenseOverrideRepository = expenseOverrideRepository;
            _grantCancellationRepo = grantCancellationRepo;
            _servicePeriodOverrideRepository = servicePeriodOverrideRepository;
            _grantRepository = grantRepository;
            _forfeitureRateOverrideRepository = forfeitureRateOverrideRepository;
            _fairValueOverrideRepository = fairValueOverrideRepository;
            _awardEnumTranslator = awardEnumTranslator;
            _featureRepository = featureRepository;
        }

        // Service Period Override Methods
        /// <inheritdoc cref="IBulkAccountingUpdateService.GetServicePeriodOverridesAsync"/>
        [Trace]
        public Task<IList<ServicePeriodGet>> GetServicePeriodOverridesAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            return _servicePeriodOverrideRepository.GetServicePeriodOverridesAsync(companyId, awardIds, optionIds);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.DeleteServicePeriodOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteServicePeriodOverridesAsync(long[] overrideIds, long companyId)
        {
            return await _servicePeriodOverrideRepository.DeleteServicePeriodOverridesAsync(overrideIds, companyId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.DeleteFairValueOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteFairValueOverridesAsync(IList<FairValueOverrideDelete> deleteFairValueOverrides, long companyId)
        {
            return await _fairValueOverrideRepository.DeleteFairValueOverridesAsync(deleteFairValueOverrides, companyId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.CreateServiceOverridesAsync"/>
            [Trace]
        public async Task<ISaveResult> CreateServiceOverridesAsync(IList<ServicePeriod> servicePeriodOverride, int userId, int companyId)
        {
            return await _servicePeriodOverrideRepository.CreateServiceOverridesAsync(servicePeriodOverride, userId, companyId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.UpdateServicePeriodOverrideAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateServicePeriodOverrideAsync(IList<ServicePeriodUpdate> updateServicePeriodOverrides, long userId, long companyId)
        {
            return await _servicePeriodOverrideRepository.UpdateServiceOverridesAsync(updateServicePeriodOverrides, userId, companyId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.UpdateForfeitureRateOverrideAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateForfeitureRateOverrideAsync(IList<ForfeitureRateOverrideUpdate> updateForfeitureRateOverrides, long userId, long companyId)
        {
            return await _forfeitureRateOverrideRepository.UpdateForfeitureRateOverridesAsync(updateForfeitureRateOverrides, userId, companyId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.CreateForfeitureRateOverrideAsync"/>
        [Trace]
        public async Task<ISaveResult> CreateForfeitureRateOverrideAsync(IList<ForfeitureRateOverrideCreate> createForfeitureRateOverrides, long userId, long companyId)
        {
            return await _forfeitureRateOverrideRepository.CreateForfeitureRateOverridesAsync(createForfeitureRateOverrides, userId, companyId);
        }

        // Expense Override Methods
        /// <inheritdoc cref="IBulkAccountingUpdateService.GetExpenseOverrides"/>
        public async Task<IList<BulkExpenseOverride>> GetExpenseOverrides(long companyID, List<long> awardIds, List<long> optionIds)
        {
            var expenseOverrides = await _expenseOverrideRepository.GetExpenseOverrides(companyID, awardIds, optionIds);
            return expenseOverrides;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.AddExpenseOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> AddExpenseOverridesAsync(IList<BulkExpenseOverride> newExpenseOverrides, long companyId, int userId)
        {
            return await _expenseOverrideRepository.AddExpenseOverridesAsync(newExpenseOverrides, companyId, userId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.UpdateExpenseOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateExpenseOverridesAsync(IList<BulkExpenseOverride> newExpenseOverrides, long companyId, int userId)
        {
            return await _expenseOverrideRepository.AddExpenseOverridesAsync(newExpenseOverrides, companyId, userId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.DeleteExpenseOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteExpenseOverridesAsync(IList<BulkExpenseOverrideDelete> deleteExpenseOverrides, long companyId)
        {
            return await _expenseOverrideRepository.DeleteExpenseOverridesAsync(deleteExpenseOverrides, companyId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.GetCancellationExpenseTreatmentAsync"/>
        [Trace]
        public Task<IList<CancellationExpenseTreatment>> GetCancellationExpenseTreatmentAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            return _grantCancellationRepo.GetCancellationExpenseTreatmentAsync(companyId, awardIds, optionIds);
        }


        /// <inheritdoc cref="IBulkAccountingUpdateService.GetForfeitureRateOverridesAsync"/>
        [Trace]
        public Task<IList<ForfeitureRateOverride>> GetForfeitureRateOverridesAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            return _forfeitureRateOverrideRepository.GetForfeitureRateOverrideAsync(companyId, awardIds, optionIds);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.UpdateCancellationExpenseTreatmentAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateCancellationExpenseTreatmentAsync(BulkCancellationExpenseTreatmentToUpdate bulkCancellationExpenseTreatmentToUpdate, long[] cancellationIds, long companyId, int userId)
        {
            var result = await _grantCancellationRepo.UpdateCancellationExpenseTreatmentAsync(bulkCancellationExpenseTreatmentToUpdate, cancellationIds, companyId, userId);
            return result;
        }

        // Other Bulk Accounting Update Methods
        /// <inheritdoc cref="IBulkAccountingUpdateService.AwardAndOptionsListAsync"/>
        [Trace]
        public async Task<List<IAward>> AwardAndOptionsListAsync(int userId, int companyId, int pageSize, int grantsLoaded, int awardsLoaded,
               Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn = "Id", bool sortDescending = false, bool loadAll = false)
        {
            var awards = await _bulkAccountingUpdateRepository.AwardAndOptionsListAsync(userId, companyId, pageSize, grantsLoaded, awardsLoaded,
              filters, asOfDate, sortColumn, sortDescending, loadAll);
            return awards;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.CountAllRestrictedAwardsAsync"/>
        [Trace]
        public async Task<int> CountAllRestrictedAwardsAsync(int userId, int companyId, Dictionary<string, List<string>> filters)
        {
            var count = await _bulkAccountingUpdateRepository.CountAllRestrictedAwardsAsync(userId, companyId, filters);
            return count;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.CountAllOptionsAsync"/> 
        [Trace]
        public async Task<int> CountAllOptionsAsync(int userId, int companyId, Dictionary<string, List<string>> filters)
        {
            var count = await _bulkAccountingUpdateRepository.CountAllOptionsAsync(userId, companyId, filters);
            return count;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.GetExperienceGroupAsync"/>
        [Trace]
        public async Task<BulkAccounting> GetExperienceGroupAsync(int companyId)
        {
            var experienceGroups = await _bulkAccountingUpdateRepository.GetExperienceGroupAsync(companyId);

            return experienceGroups;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.GetGrantInfo"/>
        public async Task<IList<BulkGrantInfo>> GetGrantInfo(long companyID, List<long> awardIds, List<long> optionIds)
        {
            var grantInfo = await _grantRepository.GetGrantInfo(companyID, awardIds, optionIds);
            return grantInfo;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.UpdateGrantInfoAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateGrantInfoAsync(int companyId, BulkGrantInfoToUpdate bulkGrantInfoToUpdate, List<long> awardIds, List<long> optionIds, int userId)
        {
            var result = await _grantRepository.UpdateGrantInfoAsync(companyId, bulkGrantInfoToUpdate, awardIds, optionIds, userId);
            return result;
        }

        // Fair value Override Methods
        /// <inheritdoc cref="IBulkAccountingUpdateService.GetFairValueOverridesAsync"/>
        [Trace]
        public async Task<IList<FairValueOverride>> GetFairValueOverridesAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            var awardOptionFactory = new AwardOptionFactory();

            var fairValueOverridesOption = await _fairValueOverrideRepository.GetFairValueOverridesForOptionsAsync(companyId, optionIds);
            var fairValueOverridesAward = await _fairValueOverrideRepository.GetFairValueOverridesForAwardsAsync(companyId, awardIds);

            var fairValueOverrides = fairValueOverridesOption.Concat(fairValueOverridesAward)
                .OrderBy(fairValueOverride => fairValueOverride.GrantNumber)
                .ThenBy(fairValueOverride => fairValueOverride.AsOfDate)
                .ToList();

            var isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            return fairValueOverrides.Select(fairValueOverride =>
            {
                var perfAwardType = _awardEnumTranslator.TranslatePerformanceAwardType((int)fairValueOverride.PerformanceAwardTypeId);
                var translatedAwardType = _awardEnumTranslator.TranslateAwardType(fairValueOverride.AwardType);
                var constructedAwardType = awardOptionFactory.Construct(translatedAwardType, perfAwardType, fairValueOverride.IsAutogenerated).AwardType;
                var awardType = _awardEnumTranslator.TranslateBankingToHybridAwardType(constructedAwardType,
                    fairValueOverride.IsHybridModel, isPerformanceHybridEnabled);

                fairValueOverride.IsPerformanceHybridModel = isPerformanceHybridEnabled;
                fairValueOverride.VestDate = isPerformanceHybridEnabled ? fairValueOverride.VestDate : null;
                fairValueOverride.PerformanceCycle = awardType.IsPerformanceHybridGrant() ? fairValueOverride.PerformanceCycle : null;
                fairValueOverride.MetricName = awardType.IsPerformanceHybridGrant() ? fairValueOverride.MetricName : null;
                fairValueOverride.MetricNumber = awardType.IsPerformanceHybridGrant() ? fairValueOverride.MetricNumber : null;

                return fairValueOverride;
            }).ToList();
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.AddFairValueOverridesAsync"/>
        public async Task<ISaveResult> AddFairValueOverridesAsync(IList<FairValueOverrideAdd> fairValueOverrides, long companyId, long userId)
        {
            return await _fairValueOverrideRepository.AddFairValueOverridesAsync(fairValueOverrides, companyId, userId);
        }

        ///<inheritdoc cref="IBulkAccountingUpdateService.UpdateFairValueOverridesAsync"/>
        public async Task<ISaveResult> UpdateFairValueOverridesAsync(IList<FairValueOverrideUpdate> updatedFairValueOverrides, long companyId, long userId)
        {
            return await _fairValueOverrideRepository.UpdateFairValueOverridesAsync(updatedFairValueOverrides, companyId, userId);
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.DeleteForfeitureRateOverridesAsync"/>
        [Trace]
        public Task<ISaveResult> DeleteForfeitureRateOverridesAsync(long[] overrideIds, long companyId)
        {
            return _forfeitureRateOverrideRepository.DeleteForfeitureRateOverridesAsync(overrideIds, companyId);
        }
    }
}
