using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_AWARD_GRANT_CODE_Configuration : EntityTypeConfiguration<EMS_AWARD_GRANT_CODE>
    {
        public EMS_AWARD_GRANT_CODE_Configuration()
        {
            
                Property(e => e.GRANTAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTCODE1)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE2)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE3)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE4)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE5)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE6)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE7)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE8)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE9)
                .IsUnicode(false);

            
                Property(e => e.GRANTCODE10)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTAWARDCODE)
                .IsUnicode(false);
        }
    }
}
