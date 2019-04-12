using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_PLAN_RESERVE_SHARES_Configuration : EntityTypeConfiguration<ESPP_PLAN_RESERVE_SHARES>
    {
        public ESPP_PLAN_RESERVE_SHARES_Configuration()
        {
            Property(e => e.ESPPPLANID)
                .HasPrecision(38, 0);

            Property(e => e.RESERVESHARES)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
