using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_STOCK_EXCHANGE_TICKERS_Configuration : EntityTypeConfiguration<EMS_STOCK_EXCHANGE_TICKERS>
    {
        public EMS_STOCK_EXCHANGE_TICKERS_Configuration()
        {
            Property(e => e.XIEXCHANGEID)
                .IsUnicode(false);

            Property(e => e.TICKERSYMBOL)
                .IsUnicode(false);

            Property(e => e.SECURITYNAME)
                .IsUnicode(false);

            Property(e => e.CURRENCY)
                .IsUnicode(false);
        }
    }
}
