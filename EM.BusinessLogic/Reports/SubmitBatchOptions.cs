using System.Collections.Generic;

namespace EM.BusinessLogic.Reports
{
    public class SubmitBatchOptions
    {
        public Dictionary<int, string> FiscalPeriods { get; set; }
        public Dictionary<string, string> MonthQuarterly { get; set; }

        public SubmitBatchOptions()
        {
            FiscalPeriods = new Dictionary<int, string>();
            MonthQuarterly = new Dictionary<string, string>();
        }       
    }
}
