using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_WEB_SITE_SESSION_VAR_Configuration : EntityTypeConfiguration<BS__EMS_WEB_SITE_SESSION_VAR>
    {
        public BS__EMS_WEB_SITE_SESSION_VAR_Configuration()
        {
            Property(e => e.SESSIONID)
                .HasPrecision(38, 0);

            Property(e => e.KEY)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.VALUE)
                .IsUnicode(false);

        }
    }
}
