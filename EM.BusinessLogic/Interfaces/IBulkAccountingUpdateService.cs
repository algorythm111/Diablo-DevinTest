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
         List<IAward> AwardAndOptionsList(int userId, int companyId, int pageSize, int grantsLoaded, int awardsLoaded,
            Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn = "Id", bool sortDescending = false, bool loadAll = false);

        int CountAllRestrictedAwards(int userId, int companyId, Dictionary<string, List<string>> filters);

         int CountAllOptions(int userId, int companyId, Dictionary<string, List<string>> filters);
         string GetEquityHolderExperience(decimal equityHolderId, DateTime asOfDate);

         BulkAccounting GetExperienceGroup(int companyId);
      }





}