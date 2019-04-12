using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_FISCAL_PERIOD_Configuration : EntityTypeConfiguration<EMS_FISCAL_PERIOD>
    {
        public EMS_FISCAL_PERIOD_Configuration()
        {
            
                Property(e => e.FISCALPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.MONTHQUARTERFLAG)
                .IsUnicode(false);

            
                Property(e => e.FISCALPERIODCODE)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
