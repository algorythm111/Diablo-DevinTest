using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_TYPE_GROUP_Configuration : EntityTypeConfiguration<NOTIFICATION_TYPE_GROUP>
    {
        public NOTIFICATION_TYPE_GROUP_Configuration()
        {
            ToTable("NOTIFICATION_GROUP");
            HasKey(x => new { x.TYPIEID, x.NOTIFICATIONGROUPID });
            HasRequired(x => x.NOTIFICATION_GROUP)
                .WithMany(x => x.NOTIFICATION_TYPE_GROUPS)
                .HasForeignKey(x => x.NOTIFICATIONGROUPID);
            HasRequired(x => x.NOTIFICATION_TYPE)
                .WithMany(x => x.NOTIFICATION_TYPE_GROUPS)
                .HasForeignKey(x => x.TYPIEID);
            Property(x => x.NOTIFICATIONGROUPID).HasPrecision(38, 0);
            Property(x => x.TYPIEID).HasPrecision(38, 0);
        }
    }
}
