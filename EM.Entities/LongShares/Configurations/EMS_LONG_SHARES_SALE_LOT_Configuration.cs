using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.LongShares.Configurations
{
    public class EMS_LONG_SHARES_SALE_LOT_Configuration : EntityTypeConfiguration<EMS_LONG_SHARES_SALE_LOT>
    {
        public EMS_LONG_SHARES_SALE_LOT_Configuration()
        {
            Property(e => e.SALEID)
            .HasPrecision(38, 0);

            Property(e => e.LOTID)
            .HasPrecision(38, 0);

            Property(e => e.SHARES)
            .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);
        }
    }
}
