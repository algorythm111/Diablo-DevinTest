using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_AUTOMATION_Configuration : EntityTypeConfiguration<NOTIFICATION_AUTOMATION>
    {
        public NOTIFICATION_AUTOMATION_Configuration()
        {
            Property(e => e.NOTIFICATIONAUTOMATIONID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.ENABLED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.TYPETEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPETEMPLATEEDITABLE)
             .IsFixedLength()
             .IsUnicode(false);

            HasMany(e => e.NOTIFICATION_SCHEDULE)
                .WithRequired(e => e.NOTIFICATION_AUTOMATION)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.NOTIFICATION_TYPE_TEMPLATE)
                .WithMany()
                .HasForeignKey(e => e.TYPETEMPLATEID)
                .WillCascadeOnDelete(true);
        }
    }
}
