using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Awards;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IDividendRepository
    {
        (List<DividendAndDeu> dividendsAndDeus, int totalCount) GetDividendsAndDeus(int companyId, int pageSize, int pageNum,
            Dictionary<string, List<string>> filters,
            DateTime asOfDate, string sortColumn = "RecordDate", bool sortDescending = false, bool loadAll = false, bool isPreview = false);

        List<DividendTransaction> CreateDividendPreview(Dividend dividend, int companyId, int userId = 0);
        List<DividendTransaction> CreateDividendEquivalentPreview(DEU dividend, int companyId, int userId = 0);
        ISaveResult CreateDividend(Dividend dividend, int companyId, int userId);
        ISaveResult CreateDividendEquivalent(DEU dividend, int companyId, int userId);
        Dividend GetDividendDetails(int dividendId, int companyId, bool isPreviewDetail = false);
        DEU GetDividendEquivalentDetails(int dividendId, int companyId, bool isPreviewDetail = false);
        ISaveResult DeleteDividend(int dividendId, int userId);
        ISaveResult DeleteDividendEquivalent(int dividendEquivId, int userId, int companyId);
        ISaveResult SaveDividendEquivalent(DEU dividend);
        List<DividendTransaction> GetDivTransactions(int companyId, int pageSize, int page);
        List<DividendTransaction> GetDivEquivTransactions(int companyId, int pageSize, int page);
        int GetDividendTransactionsCount(int companyId);
        int GetDividendEquivalentTransactionsCount(int companyId);
        DEUVestingScheduleDetails GetDeuVestingScheduleDetails(int divEquivId, int companyId);
        List<DEVestingSegment> GetDEVestingSegments(int divEquivId, DateTime asOfDate);
        ISaveResult UpdateDeVestingScheduleSegments(int divEquivId, DateTime asOfDate, List<DEVestingSegment> deVestingSegments);
        ISaveResult DeleteDividendEquivalentTransaction(int dividendEquivId, int companyId);
        ISaveResult DeleteDividendTransaction(int divTransactionId);

        List<DeuCancellation> GetDeuDetailsForCancellations(int awardId, DateTime asOfDate, int companyId);
        void SetRestrictionPredicate(int userId, int companyId);
       
        /// <summary>
        /// Delete Dividend/Deu Transaction Preview
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isDeu"></param>
        /// <returns></returns>
        ISaveResult DeleteDividendAndDeuTransactionPreview(int id, bool isDeu);
        void CancelTransferDEUs(int companyId, TransferData transferData);
    }
}
