using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class SubmitBatchOptionsDTO
    {
        public Dictionary<int, string> FiscalPeriods { get; set; }
        public Dictionary<string, string> MonthQuarterly { get; set; }

        public SubmitBatchOptionsDTO()
        {
            FiscalPeriods = new Dictionary<int, string>();
            MonthQuarterly = new Dictionary<string, string>();
        }
    }
}
