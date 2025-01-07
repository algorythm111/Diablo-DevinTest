namespace EM.Services.Helpers
{
    public static class JobNames
    {
        public const string TaLetterEnqueue = "EM_EnqueueTaLetters";
        public const string NotificationQueueItemsForProcessing = "EM_QueueItemsForProcessing";
        public const string NotificationChangeQueueStatus = "EM_ChangeQueueStatusOfItemsReadyToBeProcessed";
        public const string NotificationProcessQueueItems = "EM_ProcessNotificationQueueItems";
        public const string DocumentManagementProcessEnvelopeEvents = "EM_ProcessEnvelopeEvents";
        public const string DocumentManagementProcessEnvelopeReleaseQueue = "EM_ProcessEnvelopeReleaseQueue";
        public const string LongSharesQueueLotsForProcessing = "EM_QueueLotsForProcessing";
        public const string LongSharesCheckOrderAndUpdateSaleStatus = "EM_CheckOrderAndUpdateSaleStatus";
        public const string LongSharesQueueBatchedLotsForProcessing = "EM_QueueBatchedLotsForProcessing";
        public const string LongSharesLotSaleOrdersSplitDayAndCancelExpired = "EM_LotSaleOrdersSplitDayAndCancelExpired";
        public const string LongSharesProcessImportedLots = "EM_ProcessImportedLots";
        public const string LongSharesProcessQueuedLotTransactions = "EM_ProcessQueuedLotTransactions";
        public const string LongSharesCancelPendingBlackoutOrders = "EM_CancelPendingBlackoutOrders";
        public const string DocumentManagementMigrationMigrateCompanies = "EM_MigrateCompanies";
        public const string LongSharesCompleteUnprocessedSoldLsTransactions = "EM_CompleteUnprocessedSoldLsTransactions";
        public const string DeltaFilesDeleteRedundantDeltaHistoryRecords = "EM_DeleteRedundantDeltaHistoryRecords";
    }
}