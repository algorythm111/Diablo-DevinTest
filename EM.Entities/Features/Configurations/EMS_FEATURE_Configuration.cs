using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Features.Configurations
{
    public class EMS_FEATURE_Configuration : EntityTypeConfiguration<EMS_FEATURE>
    {
        public EMS_FEATURE_Configuration()
        {
            Property(e => e.FEATUREID)
                .HasPrecision(38, 0);

            Property(e => e.FEATURECODE)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);
        }
    }
}
