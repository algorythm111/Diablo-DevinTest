using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_CONFIG_Configuration : EntityTypeConfiguration<NOTIFICATION_CONFIG>
    {
        public NOTIFICATION_CONFIG_Configuration()
        {
            ToTable("NOTIFICATION_CONFIG");
            HasKey(x => new { x.COMPANYID, x.NOTIFICATIONCONFIGNAMEID });
            HasRequired(x => x.NOTIFICATION_CONFIG_NAME).WithMany().HasForeignKey(x => x.NOTIFICATIONCONFIGNAMEID);
            Property(x => x.COMPANYID).HasPrecision(38, 0);
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);
            Property(x => x.NOTIFICATIONCONFIGNAMEID).HasPrecision(38, 0);
            Property(x => x.VALUE).IsUnicode(false).HasMaxLength(256);
        }
    }
}
