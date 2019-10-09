using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.LongShares.Configurations
{
    public class EMS_LONG_SHARES_TRANSACTION_Configuration : EntityTypeConfiguration<EMS_LONG_SHARES_TRANSACTION>
    {
        public EMS_LONG_SHARES_TRANSACTION_Configuration()
        {

            Property(e => e.TRANSACTIONID)
            .HasPrecision(38, 0);

            Property(e => e.LOTID)
            .HasPrecision(38, 0);

            Property(e => e.FIXORDERID)
            .HasPrecision(38, 0);

            Property(e => e.TRANSACTIONSHARES)
            .HasPrecision(38, 0);

            Property(e => e.MARKETPRICE)
            .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

            Property(e => e.REQUESTTRANSACTIONID)
            .HasPrecision(38, 0);
        }

    }
}
