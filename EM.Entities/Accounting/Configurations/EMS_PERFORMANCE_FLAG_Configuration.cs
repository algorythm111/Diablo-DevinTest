using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    class EMS_PERFORMANCE_FLAG_Configuration : EntityTypeConfiguration<EMS_PERFORMANCE_FLAG>
    {
        public EMS_PERFORMANCE_FLAG_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.PERFORMANCEFLAGID)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            
                Property(e => e.AWARDNUMBER)
                .IsUnicode(false);

            
                Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.FLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
