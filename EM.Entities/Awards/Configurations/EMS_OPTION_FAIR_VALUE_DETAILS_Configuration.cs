using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPTION_FAIR_VALUE_DETAILS_Configuration : EntityTypeConfiguration<EMS_OPTION_FAIR_VALUE_DETAILS>
    {
        public EMS_OPTION_FAIR_VALUE_DETAILS_Configuration()
        {
            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.FAIRVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.VOLATILITYRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.PRICINGTERM)
                .HasPrecision(38, 0);

            
                Property(e => e.MARKETPRICEATGRANT)
                .HasPrecision(38, 0);

            
                Property(e => e.RISKFREEINTERESTRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDRATE)
                .HasPrecision(38, 0);

                Property(e => e.METRIC)
                .HasPrecision(38, 0);


            Property(e => e.DIVIDENDPERIOD)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.MATERIALMODIFICATIONSTATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.VESTINGACCELERATED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OPTFVID)
                .HasPrecision(38, 0);

            
                Property(e => e.ORGINALRECORD)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
