using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_AWARD_LABEL_Configuration : EntityTypeConfiguration<EMS_AWARD_LABEL>
    {
        public EMS_AWARD_LABEL_Configuration()
        {
            Property(e => e.GRANTORAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.LOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
