using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Metrics.Configurations
{
    public class METRICS_BDBI_FILETRANSFERS_Configuration : EntityTypeConfiguration<METRICS_BDBI_FILETRANSFERS>
    {
        public METRICS_BDBI_FILETRANSFERS_Configuration()
        {
            Property(e => e.CONNECTORCOMPANYID)
                    .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                    .HasPrecision(38, 0);

            Property(e => e.CONNECTORTYPEID)
                    .HasPrecision(38, 0);

            Property(e => e.TRANSFERTYPECODE)
                    .IsUnicode(false);
            
        }
    }
}
