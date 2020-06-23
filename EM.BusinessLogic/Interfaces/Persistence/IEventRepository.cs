using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IEventRepository
    {
        //ProcessInterimAward GetRestrictedAwards(int companyId, string taxEventTypeCode, string processingType);
        ProcessInterimAward GetRestrictedAwards(int companyId, int pageSize, int page, ProcessEventsFilters processEventsFilters, bool isPiuDistribution = false);

        ISaveAwardsProcessingResult ProcessRestrictedAwards(int companyId, int userId, ProcessInterimSelectedAward processAward, bool isPiuDistribution = false);

        ProcessAwardOptions GetRestictedAwardOptions(int companyId);
        ISaveResult DeleteTaxableEvents(int companyId, int userId, int taxableEventId);

        ProcessInterimPerformanceAward GetPerformanceAwards(int companyId, int userId, ProcessPerfAwardFilters perfAwardFilters);

        ISavePerformanceEventsProcessingResult ProcessPerformanceEvents(ProcessInterimPerformanceAward processAward,
            PerformanceEventType performanceEventType, PerformanceAwardType? performanceAwardType, int companyId,
            int userId, decimal? performanceFactor = 100);

        ProcessPerformanceAwardOptions GetPerformanceAwardOptions(int companyId);
        ProcessPerformanceAwardOptions GetPiuAwardOptions(int companyId);

        ProcessInterimAward GetPiuAwards(int companyId, int pageSize, int page,  ProcessEventsFilters processEventsFilters);
        ProcessInterimPerformanceAward GetPerformanceBasedPiuAwards(int companyId, int userId, ProcessPiuAwardFilters perfAwardFilters);

        ISaveAwardsProcessingResult ProcessPIUAwards(int companyId, int userId, ProcessInterimSelectedAward processAward);

        List<InterimAward> GetPiuAwardsForRepurchase(int companyId, ProcessEventsFilters processEventsFilters, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "awardDate", bool sortDescending = false);
        int CountAllPiuAwardsForRepurchase(int companyId, ProcessEventsFilters processEventsFilters, Dictionary<string, List<string>> filters = null);
        ISaveAwardsProcessingResult ProcessPiuRepurchase(int companyId, int userId, ProcessInterimAward processAward);

        ISaveResult DeletePiuRepurchaseEvent(int repurchaseEventId);

    }
}