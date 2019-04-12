using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPTION_GRANT_PARAMETER_Configuration : EntityTypeConfiguration<EMS_OPTION_GRANT_PARAMETER>
    {
        public EMS_OPTION_GRANT_PARAMETER_Configuration()
        {
            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.PARAMCODE)
                .IsUnicode(false);

            Property(e => e.PARAMVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
