using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.PartnerIntegration.Configurations
{
    public class PARTINT_ISSUER_Configuration : EntityTypeConfiguration<PARTINT_ISSUER>
    {
        public PARTINT_ISSUER_Configuration()
        {
            Property(e => e.PARTNERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
        }
    }
}
