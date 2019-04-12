using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_SSO_MAP_Configuration : EntityTypeConfiguration<EMS_SSO_MAP>
    {
        public EMS_SSO_MAP_Configuration()
        {
            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.SSOPARTNER)
                .IsUnicode(false);

            Property(e => e.SSOLOGIN)
                .IsUnicode(false);

            Property(e => e.SSOROLE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
