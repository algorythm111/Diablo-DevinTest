using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class EMS_BLACKOUT_PERIOD_CATEGORIES_Configuration : EntityTypeConfiguration<EMS_BLACKOUT_PERIOD_CATEGORIES>
    {
        public EMS_BLACKOUT_PERIOD_CATEGORIES_Configuration()
        {
            Property(e => e.BLACKOUTPERIODID)
                .HasPrecision(38, 0);

            Property(e => e.LOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
