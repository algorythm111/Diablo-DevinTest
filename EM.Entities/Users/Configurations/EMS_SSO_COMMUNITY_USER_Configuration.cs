using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_SSO_COMMUNITY_USER_Configuration : EntityTypeConfiguration<EMS_SSO_COMMUNITY_USER>
    {
        public EMS_SSO_COMMUNITY_USER_Configuration()
        {
            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
        }
    }
}
