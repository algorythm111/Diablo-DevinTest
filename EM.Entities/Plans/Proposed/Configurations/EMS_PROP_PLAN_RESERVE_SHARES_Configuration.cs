using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PROP_PLAN_RESERVE_SHARES_Configuration : EntityTypeConfiguration<EMS_PROP_PLAN_RESERVE_SHARES>
    {
        public EMS_PROP_PLAN_RESERVE_SHARES_Configuration()
        {
            Property(e => e.PROPOSEDPLANID)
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
