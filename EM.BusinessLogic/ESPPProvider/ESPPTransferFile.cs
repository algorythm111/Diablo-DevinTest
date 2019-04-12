using System;

namespace EM.BusinessLogic.ESPPProvider
{
    public class ESPPTransferFile
    {
        public decimal ConnectorId { get; set; }
        public decimal CompanyId { get; set; }
        public decimal FileId { get; set; }
        public decimal? RetryCount { get; set; }
        public decimal? MaxRetryCount { get; set; }
        public string ProviderName { get; set; }
        public string CompanyName { get; set; }
        public string FileName { get; set; }
        public string FileNameTemplate { get; set; }
        public string TransferType { get; set; }
        public bool? ManuallyQueued { get; set; }
        public string Destination { get; set; }
        public string TransferStatus { get; set; }
        public DateTime? TransferTime { get; set; }
        public DateTime? AsOfDate { get; set; }
    }
}