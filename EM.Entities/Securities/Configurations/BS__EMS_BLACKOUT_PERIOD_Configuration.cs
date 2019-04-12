using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class BS__EMS_BLACKOUT_PERIOD_Configuration : EntityTypeConfiguration<BS__EMS_BLACKOUT_PERIOD>
    {
        public BS__EMS_BLACKOUT_PERIOD_Configuration()
        {
            Property(e => e.BLACKOUTPERIODID)
                .HasPrecision(38, 0);

            Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
