namespace EM.BusinessLogic.CustomImport
{
    public class CImpStageItem
    {
        public long TransferQueueId { get; set; }
        public long FileRecNum { get; set; }
        public long CImpLayoutColumnId { get; set; }
        public string? Value { get; set; }
    }
}
