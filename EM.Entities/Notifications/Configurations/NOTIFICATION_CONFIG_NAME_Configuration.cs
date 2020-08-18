using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_CONFIG_NAME_Configuration : EntityTypeConfiguration<NOTIFICATION_CONFIG_NAME>
    {
        public NOTIFICATION_CONFIG_NAME_Configuration()
        {
            ToTable("NOTIFICATION_CONFIG_NAME");
            HasKey(x => x.NOTIFICATIONCONFIGNAMEID);
            Property(x => x.DEFAULTVALUE).IsUnicode(false).HasMaxLength(256);
            Property(x => x.DESCRIPTION).IsUnicode(false).HasMaxLength(256);
            Property(x => x.NAME).IsUnicode(false).HasMaxLength(100).IsRequired();
            Property(x => x.NOTIFICATIONCONFIGNAMEID).HasPrecision(38, 0);
        }
    }
}
