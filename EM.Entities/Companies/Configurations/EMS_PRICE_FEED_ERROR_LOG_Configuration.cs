using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_PRICE_FEED_ERROR_LOG_Configuration : EntityTypeConfiguration<EMS_PRICE_FEED_ERROR_LOG>
    {
        public EMS_PRICE_FEED_ERROR_LOG_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.ERRORCODE)
                .HasPrecision(38, 0);

            
                Property(e => e.FEEDTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.STOCKSYMBOLCURRENCYCODE)
                .IsUnicode(false);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
