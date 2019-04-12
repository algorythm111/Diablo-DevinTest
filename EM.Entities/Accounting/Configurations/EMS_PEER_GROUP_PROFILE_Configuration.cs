using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    class EMS_PEER_GROUP_PROFILE_Configuration : EntityTypeConfiguration<EMS_PEER_GROUP_PROFILE>
    {
        public EMS_PEER_GROUP_PROFILE_Configuration()
        {
            
                Property(e => e.PEERGROUPPROFILEID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.PEERGROUPTICKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.TICKERWEIGHTINGPERCENT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
