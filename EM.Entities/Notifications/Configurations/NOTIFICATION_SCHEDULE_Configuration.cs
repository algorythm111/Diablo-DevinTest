using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_SCHEDULE_Configuration : EntityTypeConfiguration<NOTIFICATION_SCHEDULE>
    {
        public NOTIFICATION_SCHEDULE_Configuration()
        {
            Property(e => e.NOTIFICATIONSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.NOTIFICATIONAUTOMATIONID)
                .HasPrecision(38, 0);

            Property(e => e.SCHEDULEID)
                .HasPrecision(38, 0);
        }
    }
}
