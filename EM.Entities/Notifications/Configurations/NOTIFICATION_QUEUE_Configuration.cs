using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_QUEUE_Configuration : EntityTypeConfiguration<NOTIFICATION_QUEUE>
    {
        public NOTIFICATION_QUEUE_Configuration()
        {
            Property(e => e.QUEUEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPETEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.QUEUESTATEID)
                .HasPrecision(38, 0);

            Property(e => e.NOTIFICATIONID)
                .IsUnicode(false);

            Property(e => e.TRACKINGSTATEID)
                .HasPrecision(38, 0);

            Property(e => e.TRANSACTIONID)
               .HasPrecision(38, 0);

            Property(e => e.MANUAL)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
