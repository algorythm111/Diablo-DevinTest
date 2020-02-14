using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting
{
    [Table("EMS_PEER_GROUP_TICKER_PRICES")]
    public partial class EMS_PEER_GROUP_TICKER_PRICES
    {
        [Key]
        public decimal PEERGROUPTICKERPRICEID { get; set; }

        public decimal PEERGROUPTICKERID { get; set; }

        public DateTime PRICEDATE { get; set; }

        public decimal PRICE { get; set; }

        public decimal? PEERGROUPVOLCALCID { get; set; }

        public virtual EMS_PEER_GROUP_TICKERS EMS_PEER_GROUP_TICKERS { get; set; }
    }
}
