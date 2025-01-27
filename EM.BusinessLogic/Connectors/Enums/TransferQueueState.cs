namespace EM.BusinessLogic.Connectors.Enums
{
    /// <remarks>
    /// The integer values match the QUEUESTATEID field in EMS_TRANSFER_QUEUE_STATE
    /// </remarks>
    public enum TransferQueueState
    {
        None = 0,
        WaitingDependency = 1,
        WaitingCache = 2,
        Pending = 3,
        Transforming = 4,
        PreImporting = 5,
        Importing = 8,
        Completed = 9,
        Failed = 10,
        WaitingDelayed = 11,
        Validating = 12,
        Cancelled = 13
    }
}
