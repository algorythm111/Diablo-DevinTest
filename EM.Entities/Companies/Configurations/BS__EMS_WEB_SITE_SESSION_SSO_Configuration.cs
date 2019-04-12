using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_WEB_SITE_SESSION_SSO_Configuration : EntityTypeConfiguration<BS__EMS_WEB_SITE_SESSION_SSO>
    {
        public BS__EMS_WEB_SITE_SESSION_SSO_Configuration()
        {
            Property(e => e.SESSIONID)
                .HasPrecision(38, 0);

            Property(e => e.SUID)
                .IsUnicode(false);

            Property(e => e.UNIQUENAMEIDENTIFIER)
                .IsUnicode(false);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
        }
    }
}
