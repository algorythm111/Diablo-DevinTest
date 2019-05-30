using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessPerformanceAwardOptionsDTO
    {
        public ProcessPerformanceAwardOptionsDTO()
        {
            EventTypes = new Dictionary<int, string>();
            OverrideAcctEffectiveDateTypes = new Dictionary<int, string>();
            PerformanceModel = new Dictionary<int, string>();
        }

        public Dictionary<int, string> EventTypes { get; set; }
        public Dictionary<int, string> OverrideAcctEffectiveDateTypes { get; set; }
        public Dictionary<int, string> PerformanceModel { get; set; }
    }
}