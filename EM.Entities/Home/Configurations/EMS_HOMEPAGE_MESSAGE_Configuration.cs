using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Home.Configurations
{
    public class EMS_HOMEPAGE_MESSAGE_Configuration : EntityTypeConfiguration<EMS_HOMEPAGE_MESSAGE>
    {
        public EMS_HOMEPAGE_MESSAGE_Configuration()
        {
            Property(e => e.HOMEPAGEMSGID)
              .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.MESSAGETITLE)
                .IsUnicode(false);

            Property(e => e.MESSAGE)
                .IsUnicode(false);
            
            Property(e => e.WIDGET)
                .IsUnicode(false);

        }
    }
}
