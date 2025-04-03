using EM.BusinessLogic.Awards;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.DTO.BulkAccountingUpdate.Override.FairValueOverride;

namespace EM.BusinessLogic.Interfaces
{
    public interface IBulkAccountingUpdateService
    {
        /// <summary>
        /// Returns all Awards and options list
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="grantsLoaded"></param>
        /// <param name="awardsLoaded"></param>
        /// <param name="filters"></param>
        /// <param name="asOfDate"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <param name="loadAll"></param>
        /// <returns></returns>
        Task<List<IAward>> AwardAndOptionsListAsync(int userId, int companyId, int pageSize, int grantsLoaded, int awardsLoaded,
           Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn = "Id", bool sortDescending = false, bool loadAll = false);

        /// <summary>
        /// Count all the Restricted Awards
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<int> CountAllRestrictedAwardsAsync(int userId, int companyId, Dictionary<string, List<string>> filters);

        /// <summary>
        /// Count all Optons
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<int> CountAllOptionsAsync(int userId, int companyId, Dictionary<string, List<string>> filters);

        /// <summary>
        /// Get all Experience Group
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>

        Task<BulkAccounting> GetExperienceGroupAsync(int companyId);

        /// <summary>
        /// Returns all the grantInfo details of the selected grants.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        Task<IList<BulkGrantInfo>> GetGrantInfo(long companyID, List<long> awardIds, List<long> optionIds);

        /// <summary>
        /// Returns all the expense overrides of the selected grants.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        Task<IList<BulkExpenseOverride>> GetExpenseOverrides(long companyID, List<long> awardIds, List<long> optionIds);

        /// <summary>
        /// Updates a grant info for selected grants
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="bulkGrantInfoToUpdate"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateGrantInfoAsync(int companyId, BulkGrantInfoToUpdate bulkGrantInfoToUpdate, List<long> awardIds, List<long> optionIds, int userId);

        /// <summary>
        /// Updates a cancellation expense treatment for selected grants
        /// </summary>
        /// <param name="bulkCancellationExpenseTreatmentToUpdate"></param>
        /// <param name="cancellationIds"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateCancellationExpenseTreatmentAsync(BulkCancellationExpenseTreatmentToUpdate bulkCancellationExpenseTreatmentToUpdate, long[] cancellationIds, long companyId, int userId);

        /// <summary>
        /// Get all cancellation expense treatment data from repository based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="CancellationExpenseTreatment"</returns>
        Task<IList<CancellationExpenseTreatment>> GetCancellationExpenseTreatmentAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Get all forfeiture Rate Override data from repository based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="ForfeitureRateOverride"</returns>
        Task<IList<ForfeitureRateOverride>> GetForfeitureRateOverridesAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Create Service Override for selected grants
        /// </summary>
        /// <param name="servicePeriodOverride"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateServiceOverridesAsync(IList<ServicePeriod> servicePeriodOverride, int userId, int companyId);

        /// <summary>
        /// Updates service period override to the grant in the database
        /// </summary>
        /// <param name="updateServicePeriodOverrides"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateServicePeriodOverrideAsync(IList<ServicePeriodUpdate> updateServicePeriodOverrides, long userId, long companyId);

        /// <summary>
        /// Updates forfeiture rate override to the grant in the database
        /// </summary>
        /// <param name="updateForfeitureRateOverrides"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateForfeitureRateOverrideAsync(IList<ForfeitureRateOverrideUpdate> updateForfeitureRateOverrides, long userId, long companyId);


        /// <summary>
        /// creates forfeiture rate override to the grant in the database
        /// </summary>
        /// <param name="createForfeitureRateOverrides"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateForfeitureRateOverrideAsync(IList<ForfeitureRateOverrideCreate> createForfeitureRateOverrides, long userId, long companyId);

        /// <summary>
        /// Get all service-period override data from repository based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="ServicePeriod"</returns>
        Task<IList<ServicePeriodGet>> GetServicePeriodOverridesAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Deletes the selected service period override(s)
        /// </summary>
        /// <param name="overrideIds"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteServicePeriodOverridesAsync(long[] overrideIds, long companyId);

        /// <summary>
        /// Deletes the selected fair value override(s)
        /// </summary>
        /// <param name="deleteFairValueOverrides"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteFairValueOverridesAsync(IList<FairValueOverrideDelete> deleteFairValueOverrides, long companyId);

        /// <summary>
        /// Adds new expense override to the grant in the database
        /// </summary>
        /// <param name="newExpenseOverrides"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> AddExpenseOverridesAsync(IList<BulkExpenseOverride> newExpenseOverrides, long companyId, int userId);

        /// <summary>
        /// Updates expense override to the grant in the database
        /// </summary>
        /// <param name="newExpenseOverrides"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateExpenseOverridesAsync(IList<BulkExpenseOverride> newExpenseOverrides, long companyId, int userId);

        /// <summary>
        /// Deletes the selected expense override(s)
        /// </summary>
        /// <param name="deleteExpenseOverrides"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteExpenseOverridesAsync(IList<BulkExpenseOverrideDelete> deleteExpenseOverrides, long companyId);

        /// <summary>
        /// Get all fair value override data from repository based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="FairValueOverride"</returns>
        Task<IList<FairValueOverride>> GetFairValueOverridesAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Adds new fair values override(s) for grants of a particular company.
        /// </summary>
        /// <param name="fairValueOverrides"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> AddFairValueOverridesAsync(IList<FairValueOverrideAdd> fairValueOverrides, long companyId, long userId);
        /// <summary>
        /// Updates fair values override(s) for grants of a particular company.
        /// </summary>
        /// <param name="updatedFairValueOverrides"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateFairValueOverridesAsync(IList<FairValueOverrideUpdate> updatedFairValueOverrides, long companyId, long userId);
        /// <summary>
        /// Delete forfeiture-rate override(s) for a company.
        /// </summary>
        /// <param name="overrideIds"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteForfeitureRateOverridesAsync(long[] overrideIds, long companyId);
    }
}