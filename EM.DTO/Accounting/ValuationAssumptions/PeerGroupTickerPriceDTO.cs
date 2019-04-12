using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class PeerGroupTickerPriceDTO
    {
        public string TickerSymbol { get; set; }
        public string TickerName { get; set; }
        public decimal TickerPrice { get; set; }
        public DateTime PriceDate { get; set; }
    }
}
