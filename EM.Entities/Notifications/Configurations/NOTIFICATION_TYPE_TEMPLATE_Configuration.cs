using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_TYPE_TEMPLATE_Configuration : EntityTypeConfiguration<NOTIFICATION_TYPE_TEMPLATE>
    {
        public NOTIFICATION_TYPE_TEMPLATE_Configuration()
        {
            Property(e => e.TYPETEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPEID)
                .HasPrecision(38, 0);

            Property(e => e.TEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPEDEFAULT)
                .IsUnicode(false)
                .IsFixedLength()
                .HasMaxLength(1);
        }
    }
}