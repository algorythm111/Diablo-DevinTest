using System.Collections.Generic;

namespace EM.BusinessLogic.Reports
{
    public class ScheduleBatchOptions
    {
        public Dictionary<int, string> Frequencies { get; set; }
        public Dictionary<int, string> PeriodTypes { get; set; }

        public ScheduleBatchOptions()
        {
            Frequencies = new Dictionary<int, string>();
            PeriodTypes = new Dictionary<int, string>();
        }
    }
}
