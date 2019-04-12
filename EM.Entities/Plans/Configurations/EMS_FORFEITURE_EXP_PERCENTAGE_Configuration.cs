using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_FORFEITURE_EXP_PERCENTAGE_Configuration : EntityTypeConfiguration<EMS_FORFEITURE_EXP_PERCENTAGE>
    {
        public EMS_FORFEITURE_EXP_PERCENTAGE_Configuration()
        {
            
                Property(e => e.FORFEITUREEXPPCTID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPERIENCEGROUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTINGYEARS)
                .HasPrecision(38, 0);

            
                Property(e => e.STATISTICALFORFEITUREPCT)
                .HasPrecision(38, 0);

            
                Property(e => e.FORFEITUREPCT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ALLEXPERIENCEGROUPS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ALLVESTINGYEARS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SAMPLEYEARS)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDTYPE)
                .IsUnicode(false);
        }
    }
}
