using EM.BusinessLogic.Awards;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface IBulkAccountingUpdateRepository
    {
        /// <summary>
        /// Returns all Awards and options list asynchronously.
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
        /// Counts all the Restricted Awards asynchronously.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<int> CountAllRestrictedAwardsAsync(int userId, int companyId, Dictionary<string, List<string>> filters);

        /// <summary>
        /// Counts all Options asynchronously.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<int> CountAllOptionsAsync(int userId, int companyId, Dictionary<string, List<string>> filters);

        /// <summary>
        /// Gets all Experience Group asynchronously.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<BulkAccounting> GetExperienceGroupAsync(int companyId);

        /// <summary>
        /// Gets the Equity Holder Experience asynchronously.
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        Task<string> GetEquityHolderExperienceAsync(decimal equityHolderId, DateTime asOfDate);

        /// <summary>
        /// Returns all the grantInfo details of the selected grants.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns></returns>
        Task<IList<BulkGrantInfo>> GetGrantInfo(long companyId, List<long> awardIds, List<long> optionIds);

        /// <summary>
        /// Updates a grant info for selected grants
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="bulkGrantInfoToUpdate"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateGrantInfoAsync(int companyId, BulkGrantInfoToUpdate bulkGrantInfoToUpdate, List<long> awardIds, List<long> optionIds);

        /// <summary>
        /// Updates cancellation expense treatment for selected grants
        /// </summary>
        /// <param name="bulkCancellationExpenseTreatmentToUpdate"></param>
        /// <param name="cancellationIds"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateCancellationExpenseTreatmentAsync(BulkCancellationExpenseTreatmentToUpdate bulkCancellationExpenseTreatmentToUpdate, List<long> cancellationIds);

        /// <summary>
        /// Returns all the expense overrides of the selected grants.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns></returns>
        Task<IList<BulkExpenseOverride>> GetExpenseOverrides(long companyId, List<long> awardIds, List<long> optionIds);

        /// <summary>
        /// Fetch all service-period override data from database based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="ServicePeriod"</returns>
        Task<IList<ServicePeriod>> GetServicePeriodOverridesAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Fetch all cancellation expense treatment data from database based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="CancellationExpenseTreatment"</returns>
        Task<IList<CancellationExpenseTreatment>> GetCancellationExpenseTreatmentAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Create Service Override for selected grants
        /// </summary>
        /// <param name="servicePeriodOverride"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateServiceOverridesAsync(IList<ServicePeriod> servicePeriodOverride, int userId, int companyId);

        /// <summary>
        /// Adds new expense override to the grant in the database
        /// </summary>
        /// <param name="expenseOverrides"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> AddExpenseOverridesAsync(IList<BulkExpenseOverride> expenseOverrides, long companyId, int userId);

        /// <summary>
        /// Deletes the selected expense override(s)
        /// </summary>
        /// <param name="deleteExpenseOverrides"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteExpenseOverridesAsync(IList<BulkExpenseOverrideDelete> deleteExpenseOverrides, long companyId);
    }
}
