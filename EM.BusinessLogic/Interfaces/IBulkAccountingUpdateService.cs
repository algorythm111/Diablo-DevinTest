using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;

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
        /// <param name="equityHolderId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
         Task<string> GetEquityHolderExperienceAsync(decimal equityHolderId, DateTime asOfDate);

        /// <summary>
        /// Get all Experience Group
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>

         Task<BulkAccounting> GetExperienceGroupAsync(int companyId);
      }





}