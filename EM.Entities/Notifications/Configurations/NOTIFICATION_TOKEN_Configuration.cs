using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_TOKEN_Configuration : EntityTypeConfiguration<NOTIFICATION_TOKEN>
    {
        public NOTIFICATION_TOKEN_Configuration()
        {
            Property(e => e.NOTIFICATIONTOKENID)
                .HasPrecision(38, 0);
            Property(e => e.QUEUEID)
                .HasPrecision(38, 0);
            Property(e => e.TOKENSTOREID)
                .HasPrecision(38, 0);
        }
    }
}
