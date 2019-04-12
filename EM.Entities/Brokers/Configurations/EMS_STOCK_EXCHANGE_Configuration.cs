using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_STOCK_EXCHANGE_Configuration : EntityTypeConfiguration<EMS_STOCK_EXCHANGE>
    {
        public EMS_STOCK_EXCHANGE_Configuration()
        {
            Property(e => e.EXCHANGEID)
                .IsUnicode(false);

            Property(e => e.MARKETTIMEZONE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.XIEXCHANGEID)
                .IsUnicode(false);

            Property(e => e.NAME)
                .IsUnicode(false);

            HasMany(e => e.EMS_FIX_BROKER_SESSION)
                .WithRequired(e => e.EMS_STOCK_EXCHANGE)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_STOCK_EXCHANGE_TICKERS)
                .WithRequired(e => e.EMS_STOCK_EXCHANGE)
                .WillCascadeOnDelete(false);

        }
    }
}
