using System;

namespace EM.DTO.Awards
{
    public class ProcessedBankingEventDTO : ProcessedEventDTO
    {        
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }
        public string MetricName { get; set; }
        public string GrantNumberWithPrefixAndSuffix { get; set; }
    }
}