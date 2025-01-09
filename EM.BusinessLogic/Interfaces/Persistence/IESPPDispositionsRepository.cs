using System;
using EM.BusinessLogic.ESPP;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;


namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPDispositionsRepository
    {
        List<ESPPDisposition> GetEsppDispositions(int companyId);
        List<ESPPDisposition> GetEsppDispositionsByEquityHolderId(int companyId, int equityHolderId);
        List<ESPPDispositionShallow> GetEsppDispositionsByEquityHolderIdShallow(int companyId, int equityHolderId);
        ESPPDisposition GetEsppDisposition(int companyId, int dispositionId);
        ISaveResult SaveEsppDisposition(int userId, ESPPDisposition disposition);
        ISaveResult SaveEsppDispositionNoTransaction(int userId, ESPPDisposition disposition);
        ISaveResult DeleteEsppDisposition(int esppDispositionId);
        List<ESPPDispositionPurchaseLot> GetPurchaseLots(int companyId, decimal eqhId, DateTime dispositionDt, int? dispositionId);
        ISaveResult UpdateDispositionPurchaseLot(int userId, ESPPDispositionPurchaseLot dispPurchLot);
        ISaveResult PersistEmployeeTransaction(int userId, ESPPDispositionPurchaseLot dispPurchLot, bool createNew);
        List<ESPPDisposition> GetEsppDispositionsWithPaging(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int CountEsppDispositions(int companyId, Dictionary<string, List<string>> filters = null);
        bool IsMultiCurrencyEnabled(int companyId);
        void SetRestrictionPredicate(int userId, int companyId);
    }
}
