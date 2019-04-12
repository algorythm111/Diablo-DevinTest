using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting
{
    [Table("EMS_PEER_GRP_CALC_TICKERS")]
    public partial class EMS_PEER_GRP_CALC_TICKERS
    {
        [Key]
        public decimal PEERGRPCALCTICKERSID { get; set; }

        public decimal PEERGROUPVOLCALCID { get; set; }

        public decimal PEERGROUPTICKERID { get; set; }

        public decimal TICKERWEIGHTINGPERCENT { get; set; }

        public decimal PERIODVOLATILITY { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_PEER_GROUP_TICKERS EMS_PEER_GROUP_TICKERS { get; set; }

        public virtual EMS_PEER_GROUP_VOL_CALC EMS_PEER_GROUP_VOL_CALC { get; set; }
    }
}
