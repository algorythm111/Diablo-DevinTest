using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_AWARD_PARAMETER_Configuration : EntityTypeConfiguration<EMS_RS_AWARD_PARAMETER>
    {
        public EMS_RS_AWARD_PARAMETER_Configuration()
        {
            Property(e => e.RSAWARDID)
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
