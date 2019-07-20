using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Awards;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ILongSharesRepository
    {
        ISaveResult SharesDepositConfirmed(int userId, SharesDepositConfirmed bo);
        LotDetails GetLotDetail(int companyId, string accountNumber);
        int UpdateLots(int companyId, int userId, Lot bo);
        List<LongShare> GetEquityHolderLongshares(int equityHolderId);
        RSSalesConfirmationResponse RSSalesConfirmation(int userId, RSSalesConfirmationRequests bo);
        void QueueLotsForProcessing();
        void ProcessQueuedLotTransactions();
    }
}
