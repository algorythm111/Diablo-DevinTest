using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_VOLATILITY_RATE_Configuration : EntityTypeConfiguration<ESPP_VOLATILITY_RATE>
    {
        public ESPP_VOLATILITY_RATE_Configuration()
        {
            
                Property(e => e.VOLATILITYRATEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.VOLATILITYRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPECTEDLIFE)
                .HasPrecision(38, 0);

            
                Property(e => e.ALLEXPECTEDLIVES)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SAMPLEEXPECTEDLIFE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            

        }
    }
}
