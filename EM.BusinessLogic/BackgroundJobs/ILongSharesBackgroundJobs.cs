namespace EM.BusinessLogic.BackgroundJobs
{
    public interface ILongSharesBackgroundJobs
    {
        void CancelPendingBlackoutOrders();
        void CancelPendingBlackoutOrdersForSecurity(int securityId);
        void ProcessQueuedLotTransactions();
        void SendBeginProcessingNotification();
        void CompleteUnprocessedSoldLsTransactions();
        void QueueBatchedLotsForProcessing();
    }
}
