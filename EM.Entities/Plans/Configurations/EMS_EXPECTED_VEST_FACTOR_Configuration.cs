using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_EXPECTED_VEST_FACTOR_Configuration : EntityTypeConfiguration<EMS_EXPECTED_VEST_FACTOR>
    {
        public EMS_EXPECTED_VEST_FACTOR_Configuration()
        {
            
               Property(e => e.EXPECTEDVESTFACTORID)
               .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            
                Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPECTEDVESTFACTOR)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDNUMBER)
                .IsUnicode(false);

            
                Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.NOOFSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.SOURCE_FLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.GRANTPACKAGECODEID)
                .HasPrecision(38, 0);

                Property(e => e.METRIC)
                .HasPrecision(38, 0);
        }
    }
}
