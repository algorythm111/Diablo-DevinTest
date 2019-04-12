using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class CommonSeriesData
    {
        public String ExternalSecuritySeriesKey { get; set; }
        public String SeriesName { get; set; }
        public decimal AuthShares { get; set; }
    }
}
