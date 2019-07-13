using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Awards
{
    public class EquityHolderESPPPurchaseDTO
    {
        public int PlanNumber { get; set; }
        public int OfferingPeriodNumber { get; set; }
        public int PurchasePeriodNumber { get; set; }
        public int SharesPurchased { get; set; }
        public decimal PurchasePrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseDateFMV { get; set; }
        public int SharesSold { get; set; }
        public int SharesAvailableForSale { get; set; }
    }
}
