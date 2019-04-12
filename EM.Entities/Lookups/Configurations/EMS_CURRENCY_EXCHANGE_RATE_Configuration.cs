using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Lookups.Configurations
{
    public class EMS_CURRENCY_EXCHANGE_RATE_Configuration : EntityTypeConfiguration<EMS_CURRENCY_EXCHANGE_RATE>
    {
        public EMS_CURRENCY_EXCHANGE_RATE_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
            Property(e => e.COUNTRYCODE)
                .IsUnicode(false);
            Property(e => e.EXCHANGERATE)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
