using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_TYPE_GROUP_Configuration : EntityTypeConfiguration<NOTIFICATION_TYPE_GROUP>
    {
        public NOTIFICATION_TYPE_GROUP_Configuration()
        {
            ToTable("NOTIFICATION_TYPE_GROUP");
            HasKey(x => new { x.TYPEID, x.NOTIFICATIONGROUPID });
            HasRequired(x => x.NOTIFICATION_GROUP)
                .WithMany(x => x.NOTIFICATION_TYPE_GROUPS)
                .HasForeignKey(x => x.NOTIFICATIONGROUPID);
            HasRequired(x => x.NOTIFICATION_TYPE)
                .WithMany(x => x.NOTIFICATION_TYPE_GROUPS)
                .HasForeignKey(x => x.TYPEID);
            Property(x => x.NOTIFICATIONGROUPID).HasPrecision(38, 0);
            Property(x => x.TYPEID).HasPrecision(38, 0);
        }
    }
}
