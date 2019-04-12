using System;

namespace EM.DTO.ESPPProvider
{
    public class ESPPTransferStatusEventDTO
    {
        public decimal ConnectorId { get; set; }
        public string ProviderName { get; set; }
        public decimal CompanyId { get; set; }
        public string CompanyName { get; set; }
        public decimal FileId { get; set; }
        public string FileName { get; set; }
        public string TransferType { get; set; }
        public decimal TransferEventLogId { get; set; }
        public string EventName { get; set; }
        public string EventStatus { get; set; }
        public decimal? RetryCount { get; set; }
        public decimal? MaxRetryCount { get; set; }
        public DateTime EventTime { get; set; }
        public string EventMessage { get; set; }
    }
}