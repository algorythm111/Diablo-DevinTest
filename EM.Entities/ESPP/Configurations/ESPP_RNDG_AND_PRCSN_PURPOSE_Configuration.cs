using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_RNDG_AND_PRCSN_PURPOSE_Configuration : EntityTypeConfiguration<ESPP_RNDG_AND_PRCSN_PURPOSE>
    {
        public ESPP_RNDG_AND_PRCSN_PURPOSE_Configuration()
        {
            Property(e => e.PURPOSEID)
                .HasPrecision(38, 0);

            Property(e => e.PURPOSE)
                .IsUnicode(false);
        }
    }
}
