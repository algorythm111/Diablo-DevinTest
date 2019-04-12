using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class BS__EMS_SECURITY_MARKET_PRICE_Configuration : EntityTypeConfiguration<BS__EMS_SECURITY_MARKET_PRICE>
    {
        public BS__EMS_SECURITY_MARKET_PRICE_Configuration()
        {
            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.MARKETPRICE)
                .HasPrecision(12, 6);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.HIGHPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.LOWPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.CLOSEPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.SPECIALPRICE)
                .HasPrecision(38, 0);
        }
    }
}
