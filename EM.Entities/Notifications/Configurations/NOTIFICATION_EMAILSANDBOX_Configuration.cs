using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_EMAILSANDBOX_Configuration : EntityTypeConfiguration<NOTIFICATION_EMAILSANDBOX>
    {
        public NOTIFICATION_EMAILSANDBOX_Configuration()
        {
            Property(e => e.EMAILID)
                .HasPrecision(38, 0);

            Property(e => e.EMAILBCC)
                .IsUnicode(false);

            Property(e => e.EMAILBODY)
                .IsUnicode(false);

            Property(e => e.EMAILSUBJECT)
                .IsUnicode(false);

            Property(e => e.SENTFROM)
                .IsUnicode(false);

            Property(e => e.SENTTO)
                .IsUnicode(false);
        }

    }
}
