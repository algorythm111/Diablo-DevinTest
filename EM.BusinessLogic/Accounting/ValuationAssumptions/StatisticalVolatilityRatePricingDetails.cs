using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class StatisticalVolatilityRatePricingDetails
    {
        public decimal? Price { get; set; }
        public decimal? PreviousPrice { get; set; }
        public DateTime PriceDate { get; set; } 
        public decimal? PercentDifference { get; set; }
    }
}
