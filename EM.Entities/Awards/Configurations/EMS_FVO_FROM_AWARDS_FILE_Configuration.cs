using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_FVO_FROM_AWARDS_FILE_Configuration : EntityTypeConfiguration<EMS_FVO_FROM_AWARDS_FILE>
    {
        public EMS_FVO_FROM_AWARDS_FILE_Configuration()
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

            
                Property(e => e.DIVIDENDPERIOD)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.OPTFVID)
                .HasPrecision(38, 0);
        }
    }
}
