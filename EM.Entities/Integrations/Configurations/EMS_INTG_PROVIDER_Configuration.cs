using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_PROVIDER_Configuration : EntityTypeConfiguration<EMS_INTG_PROVIDER>
    {
        public EMS_INTG_PROVIDER_Configuration()
        {
            Property(e => e.PROVIDERID)
                 .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
