using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_SUPPORT_Configuration : EntityTypeConfiguration<EMS_BROKER_SUPPORT>
    {
        public EMS_BROKER_SUPPORT_Configuration()
        {
            Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            Property(e => e.DISPLAYLINE1)
                .IsUnicode(false);

            Property(e => e.DISPLAYLINE2)
                .IsUnicode(false);

            Property(e => e.DISPLAYLINE3)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
