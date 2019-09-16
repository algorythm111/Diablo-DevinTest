using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Features.Configurations
{
    public class EMS_FEATURE_PARTNER_ISSUER_Configuration : EntityTypeConfiguration<EMS_FEATURE_PARTNER_ISSUER>
    {
        public EMS_FEATURE_PARTNER_ISSUER_Configuration()
        {

            Property(e => e.FEATUREID)
                .HasPrecision(38, 0);

            Property(e => e.PARTNERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.ENABLED)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
