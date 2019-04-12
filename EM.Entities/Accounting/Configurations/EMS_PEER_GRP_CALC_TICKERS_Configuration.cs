using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    class EMS_PEER_GRP_CALC_TICKERS_Configuration : EntityTypeConfiguration<EMS_PEER_GRP_CALC_TICKERS>
    {
        public EMS_PEER_GRP_CALC_TICKERS_Configuration()
        {

            Property(e => e.PEERGRPCALCTICKERSID)
                .HasPrecision(38, 0);


            Property(e => e.PEERGROUPVOLCALCID)
                .HasPrecision(38, 0);


            Property(e => e.PEERGROUPTICKERID)
                .HasPrecision(38, 0);


            Property(e => e.TICKERWEIGHTINGPERCENT)
                .HasPrecision(38, 0);


            Property(e => e.PERIODVOLATILITY)
                .HasPrecision(38, 0);


            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
