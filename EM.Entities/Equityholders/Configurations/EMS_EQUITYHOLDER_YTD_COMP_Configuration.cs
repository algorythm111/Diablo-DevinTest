using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_YTD_COMP_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_YTD_COMP>
    {
        public EMS_EQUITYHOLDER_YTD_COMP_Configuration()
        {
            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.TAXYEAR)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.SUPPLEMENTALAMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.AMOUNT)
                .HasPrecision(38, 0);

        }
    }
}
