using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_SSO_TOKEN_TRACKING_Configuration : EntityTypeConfiguration<EMS_SSO_TOKEN_TRACKING>
    {
        public EMS_SSO_TOKEN_TRACKING_Configuration()
        {
            Property(e => e.UNIQUETOKEN)
                .IsUnicode(false);

        }
    }
}
