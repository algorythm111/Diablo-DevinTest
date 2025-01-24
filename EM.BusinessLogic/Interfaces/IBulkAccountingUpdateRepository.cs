using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.BulkAccountingUpdate;

namespace EM.BusinessLogic.Interfaces
{
    public interface IBulkAccountingUpdateRepository
    {
        /// <summary>
        /// Returns all Awards and options list
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        ///  /// <param name="grantsLoaded"></param>
        /// <param name="awardsLoaded"></param>
        /// <param name="filters"></param>
        /// <param name="asOfDate"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// /// <param name="loadAll"></param>
        /// <returns></returns>
        List<IAward> AwardAndOptionsList(int userId, int companyId, int pageSize, int grantsLoaded, int awardsLoaded,
               Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn = "Id", bool sortDescending = false, bool loadAll = false);

        /// <summary>
        /// Count all the Restricted Awards
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        int CountAllRestrictedAwards(int userId, int companyId, Dictionary<string, List<string>> filters);
        /// <summary>
        /// Count all Optons
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        int CountAllOptions(int userId, int companyId, Dictionary<string, List<string>> filters);
        /// <summary>
        /// Get all Experience Group
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        BulkAccounting GetExperienceGroup(int companyId);

        /// <summary>
        /// Get all Experience Group
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        string GetEquityHolderExperience(decimal equityHolderId, DateTime asOfDate);

        /// <summary>
        /// Returns all the grantInfo details of the selected grants.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns></returns>
        Task<IList<BulkGrantInfo>> GetGrantInfo(int companyId, List<int> awardIds, List<int> optionIds);

        /// <summary>
        /// Returns all the expense overrides of the selected grants.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns></returns>
        Task<IList<BulkExpenseOverride>> GetExpenseOverrides(int companyId, List<int> awardIds, List<int> optionIds);
    }
}
