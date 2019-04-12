using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_CATEGORY_Configuration : EntityTypeConfiguration<EMS_REPORT_CATEGORY>
    {
        public EMS_REPORT_CATEGORY_Configuration()
        {
            Property(e => e.CATEGORYNAME)
                .IsUnicode(false);

            Property(e => e.CATEGORYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
