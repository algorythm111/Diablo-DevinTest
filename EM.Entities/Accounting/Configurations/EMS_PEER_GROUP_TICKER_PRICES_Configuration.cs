using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    class EMS_PEER_GROUP_TICKER_PRICES_Configuration : EntityTypeConfiguration<EMS_PEER_GROUP_TICKER_PRICES>
    {
        public EMS_PEER_GROUP_TICKER_PRICES_Configuration()
        {
            
                Property(e => e.PEERGROUPTICKERPRICEID)
                .HasPrecision(38, 0);

            
                Property(e => e.PEERGROUPTICKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.PRICE)
                .HasPrecision(38, 0);

                Property(e => e.PEERGROUPVOLCALCID)
                .HasPrecision(38, 0);

        }
    }
}
