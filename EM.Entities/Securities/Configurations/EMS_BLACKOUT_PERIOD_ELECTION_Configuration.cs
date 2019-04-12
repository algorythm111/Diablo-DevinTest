using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class EMS_BLACKOUT_PERIOD_ELECTION_Configuration : EntityTypeConfiguration<EMS_BLACKOUT_PERIOD_ELECTION>
    {
        public EMS_BLACKOUT_PERIOD_ELECTION_Configuration()
        {
            Property(e => e.BLACKOUTPERIODID)
                .HasPrecision(38, 0);

            Property(e => e.ELECTION)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
