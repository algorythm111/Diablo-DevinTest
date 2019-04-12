using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class BS__EMS_PLAN_RESERVE_SHARES_Configuration : EntityTypeConfiguration<BS__EMS_PLAN_RESERVE_SHARES>
    {
        public BS__EMS_PLAN_RESERVE_SHARES_Configuration()
        {
            Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            Property(e => e.RESERVESHARES)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.COMMENTS)
                .IsUnicode(false);
        }
    }
}
