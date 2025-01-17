using EM.BusinessLogic.Enums;
using Hangfire;

namespace EM.BusinessLogic.BackgroundJobs
{
    public interface ILongSharesBackgroundJobs
    {
        [Queue(JobNames.NGQueueId)]
        void CancelPendingBlackoutOrders();
        void CancelPendingBlackoutOrdersForSecurity(int securityId);
        [Queue(JobNames.NGQueueId)]
        void ProcessQueuedLotTransactions();
        [Queue(JobNames.NGQueueId)]
        void SendBeginProcessingNotification();
        [Queue(JobNames.NGQueueId)]
        void CompleteUnprocessedSoldLsTransactions();
        [Queue(JobNames.NGQueueId)]
        void QueueBatchedLotsForProcessing();
    }
}
