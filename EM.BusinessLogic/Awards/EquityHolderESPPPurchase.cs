using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Awards
{
    public class EquityHolderESPPPurchase
    {
        public decimal? PlanNumber { get; set; }
        public string OfferingPeriodNumber { get; set; }
        public decimal? PurchasePeriodNumber { get; set; }
        public decimal? SharesPurchased { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal? PurchaseDateFMV { get; set; }
        public int SharesSold { get; set; }
        public int SharesAvailableForSale { get; set; }
    }
}
