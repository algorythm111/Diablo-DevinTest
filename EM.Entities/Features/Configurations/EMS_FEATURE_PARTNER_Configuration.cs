using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Features.Configurations
{
    public class EMS_FEATURE_PARTNER_Configuration : EntityTypeConfiguration<EMS_FEATURE_PARTNER>
    {
        public EMS_FEATURE_PARTNER_Configuration()
        {

            Property(e => e.FEATUREID)
                .HasPrecision(38, 0);

            Property(e => e.PARTNERID)
                .HasPrecision(38, 0);

            Property(e => e.ENABLED)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
