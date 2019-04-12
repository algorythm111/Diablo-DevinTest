using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_AWARD_RELEASED_Configuration : EntityTypeConfiguration<EMS_RS_AWARD_RELEASED>
    {
        public EMS_RS_AWARD_RELEASED_Configuration()
        {
            Property(e => e.RSRELEASEDID)
                .HasPrecision(38, 0);

            Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.SHARESRELEASED)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.CLIENTSEQUENCENO)
                .IsUnicode(false);
        }
    }
}
