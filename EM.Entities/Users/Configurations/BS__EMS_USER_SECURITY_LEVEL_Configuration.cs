using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_USER_SECURITY_LEVEL_Configuration : EntityTypeConfiguration<BS__EMS_USER_SECURITY_LEVEL>
    {
        public BS__EMS_USER_SECURITY_LEVEL_Configuration()
        {
            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.MENUID)
                .HasPrecision(38, 0);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.SECURITYLEVEL)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
