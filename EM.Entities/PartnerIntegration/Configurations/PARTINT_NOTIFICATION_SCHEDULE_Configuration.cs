using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.PartnerIntegration.Configurations
{
    public class PARTINT_NOTIFICATION_SCHEDULE_Configuration : EntityTypeConfiguration<PARTINT_NOTIFICATION_SCHEDULE>
    {
        public PARTINT_NOTIFICATION_SCHEDULE_Configuration()
        {
            Property(e => e.PARTINTNOTIFICATIONSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.PARTINTNOTIFICATIONID)
                .HasPrecision(38, 0);

            Property(e => e.SCHEDULEID)
                .HasPrecision(38, 0);
        }
    }
}
