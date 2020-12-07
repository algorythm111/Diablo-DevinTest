using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class OptionPlanSeriesData
    {
        public string ExternalSecuritySeriesKey { get; set; }
        public string SeriesName { get; set; }
        public int StockOptionPlanId { get; set; }
        public int CompanyId { get; set; }
        public decimal AuthorizedSharesAllPlans { get; set; }
        public DateTime TerminationDate { get; set; }
    }
}
