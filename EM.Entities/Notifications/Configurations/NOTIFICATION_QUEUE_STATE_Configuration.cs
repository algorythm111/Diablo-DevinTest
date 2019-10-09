using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_QUEUE_STATE_Configuration : EntityTypeConfiguration<NOTIFICATION_QUEUE_STATE>
    {
        public NOTIFICATION_QUEUE_STATE_Configuration()
        {
            Property(e => e.QUEUESTATEID)
                .HasPrecision(38, 0);

            Property(e => e.QUEUESTATECODE)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);
        }
    }
}
