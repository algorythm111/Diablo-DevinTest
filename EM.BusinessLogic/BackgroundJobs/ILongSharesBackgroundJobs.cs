using EM.BusinessLogic.Enums;
using Hangfire;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface ILongSharesBackgroundJobs
    {
        [Queue(JobNames.EMQueueId)]
        void CancelPendingBlackoutOrders();
        void CancelPendingBlackoutOrdersForSecurity(int securityId);
        [Queue(JobNames.EMQueueId)]
        void ProcessQueuedLotTransactions();
        [Queue(JobNames.EMQueueId)]
        void SendBeginProcessingNotification();
        [Queue(JobNames.EMQueueId)]
        void CompleteUnprocessedSoldLsTransactions();
        [Queue(JobNames.EMQueueId)]
        void QueueBatchedLotsForProcessing();
    }
}
