using System.Collections.Generic;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessAwardOptions
    {
        public ProcessAwardOptions()
        {
            EventTypes = new Dictionary<string, string>();
            OverrideAcctEffectiveDateTypes = new Dictionary<string, string>();
            GrantPackageCodes = new Dictionary<int, string>();
        }

        public Dictionary<string, string> EventTypes { get; set; }
        public Dictionary<string, string> OverrideAcctEffectiveDateTypes { get; set; }
        public Dictionary<int, string> GrantPackageCodes { get; set; }
    }
}