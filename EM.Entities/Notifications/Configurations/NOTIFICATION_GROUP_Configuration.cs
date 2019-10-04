using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_GROUP_Configuration : EntityTypeConfiguration<NOTIFICATION_GROUP>
    {
        public NOTIFICATION_GROUP_Configuration()
        {
            Property(e => e.NOTIFICATIONGROUPID)
                .HasPrecision(38, 0);

            Property(e => e.NOTIFICATIONGROUPCODE)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            Property(e => e.FEATUREID)
                .HasPrecision(38, 0);
        }
    }
}
