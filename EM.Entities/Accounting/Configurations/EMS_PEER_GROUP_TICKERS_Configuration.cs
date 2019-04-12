using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    class EMS_PEER_GROUP_TICKERS_Configuration : EntityTypeConfiguration<EMS_PEER_GROUP_TICKERS>
    {
        public EMS_PEER_GROUP_TICKERS_Configuration ()
        {
            
                Property(e => e.PEERGROUPTICKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.TICKERNAME)
                .IsUnicode(false);

            
                Property(e => e.TICKERNAME)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }

    }
}
