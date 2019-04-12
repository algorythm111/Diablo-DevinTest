using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_ENROLLMENT_PERIOD_CNTR_Configuration : EntityTypeConfiguration<ESPP_ENROLLMENT_PERIOD_CNTR>
    {
        public ESPP_ENROLLMENT_PERIOD_CNTR_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.NEXTNUMBER)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
