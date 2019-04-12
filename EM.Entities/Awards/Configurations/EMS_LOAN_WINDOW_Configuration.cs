using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_LOAN_WINDOW_Configuration : EntityTypeConfiguration<EMS_LOAN_WINDOW>
    {
        public EMS_LOAN_WINDOW_Configuration()
        {
            Property(e => e.LOANWINDOWID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.WINDOWNAME)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
