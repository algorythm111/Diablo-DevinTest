using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Syncfusion.DocIO.DLS;

namespace EM.Entities.Metrics.Configurations
{
    public class METRICS_BDBI_DAILYSUMMARY_Configuration : EntityTypeConfiguration<METRICS_BDBI_DAILYSUMMARY>
    {
        public METRICS_BDBI_DAILYSUMMARY_Configuration()
        {
            Property(e => e.QUEUELENGTH)
                    .HasPrecision(38, 0);
        }
    }
}
