using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Taxes;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ITaxRepository
    {
        List<TaxWithholding> GetTaxWithholdings(int equityHolderId, int companyId);
        List<TaxItem> GetSimpleTaxItems(int companyId);
        List<TaxItem> GetTaxItems(int companyId);
        TaxItem GetTaxItem(int companyId, int taxItemId);
        ISaveResult SetTaxWithholding(int companyId, TaxWithholding taxWithholding, int equityHolderId, int userId, string columnField, string oldValue);
        ISaveResult DeleteTaxWithholding(int withholdingId, int companyId, int equityHolderId, int taxYear, decimal ytdAmount);
        List<TaxableEvent> GetTaxEventsByAward(int companyId, int awardId);
        Task<List<TaxItemTransaction>> GetTaxItemTransactionsAsync(int companyId, CancellationToken cancellationToken = default);
        Task<ISaveResult> SaveTaxItemTransactions(List<TaxItemTransaction> taxItemTransactions, int companyId, int userId, CancellationToken cancellationToken = default);
        Dictionary<string, string> GetTaxItemTransactionTypes();
        ISaveResult SaveTaxItem(TaxItem taxItem, int companyId, int userId);
        ISaveResult DeleteTaxItem(int taxItemId, int companyId, int userId);
        List<ExerciseTaxItem> GetTaxItemsForTransaction(int companyId, int transactionId, decimal taxableGain);
    }
}
