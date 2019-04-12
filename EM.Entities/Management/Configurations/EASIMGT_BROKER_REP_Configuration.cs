using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_BROKER_REP_Configuration : EntityTypeConfiguration<EASIMGT_BROKER_REP>
    {
        public EASIMGT_BROKER_REP_Configuration()
        {
            Property(e => e.BROKERREPID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.PCTSHARECOMMISSIONAMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.COMMISSIONMONTHDURATION)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
