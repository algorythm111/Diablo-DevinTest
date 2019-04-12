using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_AWARD_TERM_ACTION_Configuration : EntityTypeConfiguration<EMS_RS_AWARD_TERM_ACTION>
    {
        public EMS_RS_AWARD_TERM_ACTION_Configuration()
        {
            Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.TERMINATIONTYPELOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.TERMINATIONACTION)
                .IsFixedLength()
                .IsUnicode(false);

        }
    }
}
