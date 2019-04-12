using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class BS__EMS_RESTRICTION_EXEMPTED_Configuration : EntityTypeConfiguration<BS__EMS_RESTRICTION_EXEMPTED>
    {
        public BS__EMS_RESTRICTION_EXEMPTED_Configuration()
        {
            Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            Property(e => e.STATEID)
                .HasPrecision(38, 0);

            Property(e => e.LIMITATIONCATEGORYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
