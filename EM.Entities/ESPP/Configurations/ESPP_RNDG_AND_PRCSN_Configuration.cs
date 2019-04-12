using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_RNDG_AND_PRCSN_Configuration : EntityTypeConfiguration<ESPP_RNDG_AND_PRCSN>
    {
        public ESPP_RNDG_AND_PRCSN_Configuration()
        {
            Property(e => e.PURPOSEID)
                .HasPrecision(38, 0);

            Property(e => e.ESPPPLANID)
                .HasPrecision(38, 0);

            Property(e => e.PRECISION)
                .HasPrecision(38, 0);
        }
    }
}
