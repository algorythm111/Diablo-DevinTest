using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IDividendRepository
    {
        List<DividendAndDeu> GetDividendsList(int CompanyId, int pageSize, int deuAndDivsLoaded,
            Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn, bool sortDescending, bool loadAll);
        List<DividendAndDeu> GetDividendEquivalentsList(int CompanyId, int pageSize, int deuAndDivsLoaded,
            Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn, bool sortDescending, bool loadAll);

        List<DividendAndDeu> GetDividendAndDeus(int companyId, int pageSize, int pageNum,
            Dictionary<string, List<string>> filters,
            DateTime asOfDate, string sortColumn = "RecordDate", bool sortDescending = false, bool loadAll = false);

        int GetDividendAndDeuCount(int companyId, Dictionary<string, List<string>> filters);
        List<DividendTransaction> CreateDividendPreview(Dividend dividend, int companyId);
        List<DividendTransaction> CreateDividendEquivalentPreview(DEU dividend, int companyId);
        ISaveResult CreateDividend(Dividend dividend, int companyId, int userId);
        ISaveResult CreateDividendEquivalent(DEU dividend, int companyId, int userId);
        Dividend GetDividendDetails(int dividendId, int companyId);
        DEU GetDividendEquivalentDetails(int dividendId, int companyId);
        ISaveResult DeleteDividend(int dividendId, int userId);
        ISaveResult DeleteDividendEquivalent(int dividendEquivId, int userId);
        ISaveResult SaveDividendEquivalent(DEU dividend);
        List<DividendTransaction> GetDivTransactions(int companyId, int pageSize, int page);
        List<DividendTransaction> GetDivEquivTransactions(int companyId, int pageSize, int page);
        int GetDividendTransactionsCount(int companyId);
        int GetDividendEquivalentTransactionsCount(int companyId);
        DEUVestingScheduleDetails GetDeuVestingScheduleDetails(int divEquivId, int companyId);
        List<DEVestingSegment> GetDEVestingSegments(int divEquivId, DateTime asOfDate);
        ISaveResult UpdateDeVestingScheduleSegments(int divEquivId, DateTime asOfDate, List<DEVestingSegment> deVestingSegments);
        ISaveResult DeleteDividendEquivalentTransaction(int dividendEquivId);
        ISaveResult DeleteDividendTransaction(int divTransactionId);

        List<DeuCancellation> GetDeuDetailsForCancellations(int awardId, DateTime asOfDate);
    }
}
