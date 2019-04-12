using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_PRICE_FEED_CONFIG_Configuration : EntityTypeConfiguration<EMS_COMPANY_PRICE_FEED_CONFIG>
    {
        public EMS_COMPANY_PRICE_FEED_CONFIG_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.PRICEFEEDACTIVE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.EXCHANGERATEFEEDACTIVE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
