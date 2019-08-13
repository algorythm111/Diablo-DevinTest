using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.LongShares.Configurations
{
    public class EMS_LONG_SHARES_SALE_Configuration : EntityTypeConfiguration<EMS_LONG_SHARES_SALE>
    {
        public EMS_LONG_SHARES_SALE_Configuration()
        {
            Property(e => e.SALEID)
            .HasPrecision(38, 0);

            Property(e => e.FIXORDERID)
            .HasPrecision(38, 0);

            Property(e => e.SHARESSOLD)
            .HasPrecision(38, 0);

            Property(e => e.SALEPRICE)
            .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

            HasMany(e => e.EMS_LONG_SHARES_SALE_LOT)
                .WithRequired(e => e.EMS_LONG_SHARES_SALE)
                .WillCascadeOnDelete(true);
        }
    }
}
