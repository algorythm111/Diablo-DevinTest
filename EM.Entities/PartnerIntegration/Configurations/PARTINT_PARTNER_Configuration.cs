using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.PartnerIntegration.Configurations
{
    public class PARTINT_PARTNER_Configuration : EntityTypeConfiguration<PARTINT_PARTNER>
    {
        public PARTINT_PARTNER_Configuration()
        {
            Property(e => e.PARTNERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.APICLIENTID)
                .IsUnicode(false);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.DEFAULTADVISORID)
                .HasPrecision(38, 0);

            Property(e => e.SSOPROVIDERID)
                .HasPrecision(38, 0);
        }
    }
}
