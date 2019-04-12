using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class ScheduleBatchOptionsDTO
    {
        public Dictionary<int, string> Frequencies { get; set; }
        public Dictionary<int, string> PeriodTypes { get; set; }

        public ScheduleBatchOptionsDTO()
        {
            Frequencies = new Dictionary<int, string>();
            PeriodTypes = new Dictionary<int, string>();
        }
    }
}
