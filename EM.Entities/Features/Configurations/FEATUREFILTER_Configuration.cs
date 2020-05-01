using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Features.Configurations
{
    public class FEATUREFILTER_Configuration : EntityTypeConfiguration<FEATURE_FILTER>
    {
        public FEATUREFILTER_Configuration()
        {
            Property(e => e.ID)
                .HasPrecision(38, 0);

            Property(e => e.KEY)
                .IsUnicode(false);

            Property(e => e.REFERENCEID)
                .HasPrecision(38, 0);
        }
    }
}
