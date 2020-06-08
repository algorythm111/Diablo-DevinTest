namespace EM.Entities.BackgroundJobs.Models
{
    public class PendingLongShareSaleOrder
    {
        public decimal? OrderId { get; internal set; }
        public decimal CompanyId { get; internal set; }
        public decimal TransactionId { get; internal set; }
        public string TransactionStatus { get; internal set; }
        public decimal EquityHolderId { get; internal set; }
        public decimal SecurityId { get; internal set; }
    }
}
