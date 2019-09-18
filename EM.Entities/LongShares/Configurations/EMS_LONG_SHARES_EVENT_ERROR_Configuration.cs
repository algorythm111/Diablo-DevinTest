using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.LongShares.Configurations
{
    public class EMS_LONG_SHARES_EVENT_ERROR_Configuration : EntityTypeConfiguration<EMS_LONG_SHARES_EVENT_ERROR>
    {
        public EMS_LONG_SHARES_EVENT_ERROR_Configuration()
        {
            Property(e => e.LSEVENTERRORID)
            .HasPrecision(38, 0);

            Property(e => e.LOTID)
            .HasPrecision(38, 0);

            Property(e => e.TRANSACTIONID)
            .HasPrecision(38, 0);

            Property(e => e.ERRORCODE)
            .HasPrecision(38, 0);

            Property(e => e.ERRORDESCRIPTION)
            .IsUnicode(false);

        }
    }
}
