using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Services
{
    public class BulkAccountingUpdateService : IBulkAccountingUpdateService
    {
        private readonly IBulkAccountingUpdateRepository _bulkAccountingUpdateRepository;
        public BulkAccountingUpdateService(IBulkAccountingUpdateRepository bulkAccountingUpdateRepository)
        {
            _bulkAccountingUpdateRepository = bulkAccountingUpdateRepository;
        }

        [Trace]
        public List<IAward> AwardAndOptionsList(int userId, int companyId, int pageSize, int grantsLoaded, int awardsLoaded,
               Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn = "Id", bool sortDescending = false, bool loadAll = false)
        {
            var awards = _bulkAccountingUpdateRepository.AwardAndOptionsList(userId, companyId, pageSize, grantsLoaded, awardsLoaded,
              filters, asOfDate, sortColumn, sortDescending, loadAll);
            return awards;
        }

        public int CountAllRestrictedAwards(int userId, int companyId, Dictionary<string, List<string>> filters)
        {
            var count = _bulkAccountingUpdateRepository.CountAllRestrictedAwards(userId, companyId, filters);
            return count;
        }
        public int CountAllOptions(int userId, int companyId, Dictionary<string, List<string>> filters)
        {
            var count = _bulkAccountingUpdateRepository.CountAllOptions(userId, companyId, filters);
            return count;
        }
        public BulkAccounting GetExperienceGroup(int companyId)
        {
            var experienceGroups = _bulkAccountingUpdateRepository.GetExperienceGroup(companyId);

            return experienceGroups;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.GetGrantInfo"/>
        public async Task<IList<BulkGrantInfo>> GetGrantInfo(int companyID, List<int> awardIds, List<int> optionIds)
        {
            var grantInfo = await _bulkAccountingUpdateRepository.GetGrantInfo(companyID, awardIds, optionIds);
            return grantInfo;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateService.GetExpenseOverrides"/>
        public async Task<IList<BulkExpenseOverride>> GetExpenseOverrides(int companyID, List<int> awardIds, List<int> optionIds)
        {
            var expenseOverrides = await _bulkAccountingUpdateRepository.GetExpenseOverrides(companyID, awardIds, optionIds);
            return expenseOverrides;
        }
        public string GetEquityHolderExperience(decimal equityHolderId, DateTime asOfDate)
        {
            var experienceGroups = _bulkAccountingUpdateRepository.GetEquityHolderExperience(equityHolderId, asOfDate);
            return experienceGroups;
        }
    }
}
