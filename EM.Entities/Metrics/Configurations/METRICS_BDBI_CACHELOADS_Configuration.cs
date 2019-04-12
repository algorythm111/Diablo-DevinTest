using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Metrics.Configurations
{
    public class METRICS_BDBI_CACHELOADS_Configuration : EntityTypeConfiguration<METRICS_BDBI_CACHELOADS>
    {
        public METRICS_BDBI_CACHELOADS_Configuration()
        {
            Property(e => e.CONNECTORID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                    .HasPrecision(38, 0);

            Property(e => e.TABLENAME)
                    .IsUnicode(false);
            
            Property(e => e.LOADTIME)
                    .HasPrecision(38, 0);
        }
    }
}
