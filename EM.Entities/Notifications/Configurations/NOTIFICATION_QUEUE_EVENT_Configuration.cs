using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_QUEUE_EVENT_Configuration: EntityTypeConfiguration<NOTIFICATION_QUEUE_EVENT>
    {
        public NOTIFICATION_QUEUE_EVENT_Configuration()
        {
            this.HasKey(x => x.NOTIFICATIONQUEUEEVENTID);
            this.Property(x => x.NOTIFICATIONQUEUEEVENTID).HasPrecision(38, 0);
            this.Property(x => x.EMAIL).IsUnicode(false).HasMaxLength(254);
            this.Property(x => x.EVENTJSON).IsUnicode(false).HasMaxLength(4000);
            this.Property(x => x.EVENTSTRING).IsUnicode(false).HasMaxLength(254);
            this.Property(x => x.NotificationQueueEventType).HasColumnName("NOTIFICATIONQUEUEEVENTTYPEID");
            this.Property(x => x.NOTIFICATIONQUEUEID).HasPrecision(38, 0);
            this.HasRequired(x => x.NOTIFICATION_QUEUE).WithMany(x => x.NOTIFICATION_QUEUE_EVENTS).HasForeignKey(x => x.NOTIFICATIONQUEUEID);
        }
    }
}
