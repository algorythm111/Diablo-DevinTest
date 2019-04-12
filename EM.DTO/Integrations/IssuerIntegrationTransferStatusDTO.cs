using System;

namespace EM.DTO.Integrations
{
    public class IssuerIntegrationTransferStatusDTO
    {
        public int Id { get; set; }
        public string IntegrationName { get; set; }
        public string ProviderName { get; set; }
        public string IntegrationType { get; set; } // enum
        public string DatasetName { get; set; }
        public string IntegrationStatus { get; set; } // enum
        public DateTime Timestamp { get; set; }
        public string MessageDetail { get; set; }
        public string RunId { get; set; }
        public string Message { get; set; }
        public int ErrorCount { get; set; }
    }
}
