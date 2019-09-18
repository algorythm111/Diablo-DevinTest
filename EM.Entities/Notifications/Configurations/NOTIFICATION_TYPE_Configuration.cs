using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_TYPE_Configuration : EntityTypeConfiguration<NOTIFICATION_TYPE>
    {
        public NOTIFICATION_TYPE_Configuration()
        {
            Property(e => e.TYPEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPECODE)
                .IsUnicode(false);

            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            Property(e => e.NOTIFICATIONGROUPID)
                .HasPrecision(38, 0);

            Property(e => e.SYSTEMTYPE)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
