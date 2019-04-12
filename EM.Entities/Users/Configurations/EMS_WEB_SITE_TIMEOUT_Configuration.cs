using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_WEB_SITE_TIMEOUT_Configuration : EntityTypeConfiguration<EMS_WEB_SITE_TIMEOUT>
    {
        public EMS_WEB_SITE_TIMEOUT_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.TIMEOUTMINUTES)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
