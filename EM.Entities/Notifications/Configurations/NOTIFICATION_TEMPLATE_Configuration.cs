using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_TEMPLATE_Configuration : EntityTypeConfiguration<NOTIFICATION_TEMPLATE>
    {
        public NOTIFICATION_TEMPLATE_Configuration()
        {
            Property(e => e.TEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.TEMPLATECODE)
                .IsUnicode(false);

            Property(e => e.SUBJECT)
                .IsUnicode(false);

            Property(e => e.BODY)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
