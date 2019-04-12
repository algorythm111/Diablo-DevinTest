using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPTransactionsMoneyAmountRepository
    {

        List<ESPPTransactionsMoneyAmount> GetTransactionsAmounts(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = true);

        ISaveResult ExportAllPartTransactions(int companyId);

        int CountTransactions(int companyId,  Dictionary<string, List<string>> filters = null);

    }
}
