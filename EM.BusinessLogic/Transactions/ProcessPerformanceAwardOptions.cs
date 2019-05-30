using System.Collections.Generic;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessPerformanceAwardOptions
    {
        public ProcessPerformanceAwardOptions()
        {
            EventTypes = new Dictionary<int, string>();
            OverrideAcctEffectiveDateTypes = new Dictionary<int, string>();
            PerformanceModel = new Dictionary<int, string>();
        }

        public Dictionary<int, string> EventTypes { get; set; }
        public Dictionary<int, string> PerformanceModel { get; set; }
        public Dictionary<int, string> OverrideAcctEffectiveDateTypes { get; set; }
    }
}