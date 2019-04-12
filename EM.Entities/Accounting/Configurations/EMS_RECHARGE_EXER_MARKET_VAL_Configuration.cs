using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_RECHARGE_EXER_MARKET_VAL_Configuration : EntityTypeConfiguration<EMS_RECHARGE_EXER_MARKET_VAL>
    {
        public EMS_RECHARGE_EXER_MARKET_VAL_Configuration()
        {
            Property(e => e.EXERMKTVALUEID)
                .HasPrecision(38, 0);

            Property(e => e.COUNTRYCODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.EXERMARKETVALUE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

           Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

        }
    }
}
