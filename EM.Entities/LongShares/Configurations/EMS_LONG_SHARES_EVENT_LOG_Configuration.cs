using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.LongShares.Configurations
{
    public class EMS_LONG_SHARES_EVENT_LOG_Configuration : EntityTypeConfiguration<EMS_LONG_SHARES_EVENT_LOG>
    {
        public EMS_LONG_SHARES_EVENT_LOG_Configuration()
        {
            Property(e => e.EVENTID)
                .HasPrecision(38, 0);

            Property(e => e.LOTID)
                .HasPrecision(38, 0);

            Property(e => e.ORDERID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.DEPOSITID)
                .HasPrecision(38, 0);

            Property(e => e.NUMBEROFSHARES)
                .HasPrecision(38, 0);

            Property(e => e.TAXFUNDAMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.EXERCISEFUNDAMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.SALEAMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.TRANSACTIONID)
                .HasPrecision(38, 0);

            Property(e => e.SHARESSOLD)
                .HasPrecision(38, 0);

            Property(e => e.SALEPRICE)
                .HasPrecision(38, 0);

            Property(e => e.REMAININGTOBESOLD)
                .HasPrecision(38, 0);
            
            Property(e => e.SHARESTRANSFERRED)
                .HasPrecision(38, 0);

            Property(e => e.COSTBASIS)
                .HasPrecision(38, 0);
        }
    }
}
