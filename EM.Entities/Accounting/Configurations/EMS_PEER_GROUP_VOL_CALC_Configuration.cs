using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    class EMS_PEER_GROUP_VOL_CALC_Configuration : EntityTypeConfiguration<EMS_PEER_GROUP_VOL_CALC>
    {
        public EMS_PEER_GROUP_VOL_CALC_Configuration()
        {
            
                Property(e => e.PEERGROUPVOLCALCID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOOKBACKPERIOD)
                .HasPrecision(38, 0);

            
                Property(e => e.FREQUENCY)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
