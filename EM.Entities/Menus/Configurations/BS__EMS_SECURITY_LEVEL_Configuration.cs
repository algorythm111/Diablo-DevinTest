using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Menus.Configurations
{
    public class BS__EMS_SECURITY_LEVEL_Configuration : EntityTypeConfiguration<BS__EMS_SECURITY_LEVEL>
    {
        public BS__EMS_SECURITY_LEVEL_Configuration()
        {
            Property(e => e.SECURITYLEVEL)
                .HasPrecision(38, 0);

            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
