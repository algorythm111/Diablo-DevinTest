namespace EM.BusinessLogic.Enums
{
    public static class JobNames
    {
        public const string TaLetterEnqueue = "HFJOB:EM:EnqueueTaLetters";
        public const string NotificationQueueItemsForProcessing = "HFJOB:EM:QueueItemsForProcessing";
        public const string NotificationChangeQueueStatus = "HFJOB:EM:ChangeQueueStatusOfItemsReadyToBeProcessed";
        public const string NotificationProcessQueueItems = "HFJOB:EM:ProcessNotificationQueueItems";
        public const string DocumentManagementProcessEnvelopeEvents = "HFJOB:EM:ProcessEnvelopeEvents";
        public const string DocumentManagementProcessEnvelopeReleaseQueue = "HFJOB:EM:ProcessEnvelopeReleaseQueue";
        public const string LongSharesQueueLotsForProcessing = "HFJOB:EM:QueueLotsForProcessing";
        public const string LongSharesCheckOrderAndUpdateSaleStatus = "HFJOB:EM:CheckOrderAndUpdateSaleStatus";
        public const string LongSharesQueueBatchedLotsForProcessing = "HFJOB:EM:QueueBatchedLotsForProcessing";
        public const string LongSharesLotSaleOrdersSplitDayAndCancelExpired = "HFJOB:EM:LotSaleOrdersSplitDayAndCancelExpired";
        public const string LongSharesProcessImportedLots = "HFJOB:EM:ProcessImportedLots";
        public const string LongSharesProcessQueuedLotTransactions = "HFJOB:EM:ProcessQueuedLotTransactions";
        public const string LongSharesCancelPendingBlackoutOrders = "HFJOB:EM:CancelPendingBlackoutOrders";
        public const string DocumentManagementMigrationMigrateCompanies = "HFJOB:EM:MigrateCompanies";
        public const string LongSharesCompleteUnprocessedSoldLsTransactions = "HFJOB:EM:CompleteUnprocessedSoldLsTransactions";
        public const string DeltaFilesDeleteRedundantDeltaHistoryRecords = "HFJOB:EM:DeleteRedundantDeltaHistoryRecords";
        public const string EMQueueId = "hfqueue_em";


    }
}