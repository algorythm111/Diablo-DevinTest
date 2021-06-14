using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface ILongSharesBackgroundJobs
    {
        void CancelPendingBlackoutOrders();
        void CancelPendingBlackoutOrdersForSecurity(int securityId);
        [DisableConcurrentExecution(timeoutInSeconds:25*60)]
        void ProcessQueuedLotTransactions();
        void SendBeginProcessingNotification();
        void CompleteUnprocessedSoldLsTransactions();
        void QueueBatchedLotsForProcessing();
    }
}
