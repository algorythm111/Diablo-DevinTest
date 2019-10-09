using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Features.Configurations
{
    public class EMS_FEATURE_COMPANY_Configuration : EntityTypeConfiguration<EMS_FEATURE_COMPANY>
    {
        public EMS_FEATURE_COMPANY_Configuration()
        {
            Property(e => e.FEATURECOMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.FEATUREID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.ENABLED)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
