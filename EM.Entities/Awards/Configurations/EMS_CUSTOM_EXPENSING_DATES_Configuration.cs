using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_CUSTOM_EXPENSING_DATES_Configuration : EntityTypeConfiguration<EMS_CUSTOM_EXPENSING_DATES>
    {
        public EMS_CUSTOM_EXPENSING_DATES_Configuration()
        {            
            Property(e => e.CEDID)
                .IsRequired()
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity); // Identity auto-generated

            Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
            
            Property(e => e.FAIRVALUEPERSHARE)
                .HasPrecision(38, 0);
            
            Property(e => e.SHARESTOEXPENSE)
                .HasPrecision(38, 0);
            
            Property(e => e.EVF)
                .HasPrecision(38, 0);
        }
    }
}
