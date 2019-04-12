using EM.BusinessLogic.PerformanceMonitor;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IMetricsRepository
    {
        List<BdbiCacheLoads> getCacheLoads(int pageNum, DateTime? start, DateTime? end);
        List<BdbiDailyDetail> getDailyDetail(int pageNum, DateTime? start, DateTime? end);
        List<String> getBrokerNames();
        List<String> getCompanyNames(int connectorTypeId);
        List<BdbiDailyDetailForCompanies> getDailyDetailForCompaniesOnSelectedDays(int pageNum, int timeFrom, int timeTo, IEnumerable<String> companyNames, IEnumerable<DateTime?> selectedDays, DateTime? endDay);
        List<BdbiBrokerActivityDailyDetail> getBrokerActivityDailyDetail(int pageNum, IEnumerable<String> brokerNames, IEnumerable<DateTime?> selectedDays);
        List<BdbiHrpcActivity> getHrpcActivity(int pageNum, DateTime? start, DateTime? end);
        List<BdbiDailySummary> getDailySummary(int pageNum);
        List<BdbiFileTransfers> getFileTransfers(int pageNum);
    }
}
