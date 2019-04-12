using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class WarrantPlanSeriesData
    {
        public string ExternalSecuritySeriesKey { get; set; }
        public string SeriesName { get; set; }
        public string ConvertsExtSecuritySeriesKey { get; set; }
        public decimal ExercisePrice { get; set; }
        public int ExpiresInMonths { get; set; }
    }
}
