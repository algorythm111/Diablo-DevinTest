using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.FxRates.Configurations
{
    public class EMS_FXRATE_OVERRIDE_Configuration : EntityTypeConfiguration<EMS_FXRATE_OVERRIDE>
    {
        public EMS_FXRATE_OVERRIDE_Configuration()
        {
            Property(e => e.LOWRATE).HasPrecision(38, 0);
            Property(e => e.HIGHRATE).HasPrecision(38, 0);
            Property(e => e.CLOSERATE).HasPrecision(38, 0);
            Property(e => e.OPENRATE).HasPrecision(38, 0);
            Property(e => e.AVERAGERATE).HasPrecision(38, 0);
            Property(e => e.SPECIALRATE).HasPrecision(38, 0);
        }
    }
}