using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Awards
{
    public class ProcessedBankingEvent : ProcessedEvent
    {       
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string MetricName { get; set; }        
        public string GrantNumberWithPrefixAndSuffix { get; set; }
    }
}