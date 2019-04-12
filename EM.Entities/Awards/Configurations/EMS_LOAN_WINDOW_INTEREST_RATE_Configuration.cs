using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_LOAN_WINDOW_INTEREST_RATE_Configuration : EntityTypeConfiguration<EMS_LOAN_WINDOW_INTEREST_RATE>
    {
        public EMS_LOAN_WINDOW_INTEREST_RATE_Configuration()
        {
            Property(e => e.LOANWINDOWID)
                .HasPrecision(38, 0);

            Property(e => e.MINNAVLOANRATIO)
                .HasPrecision(38, 0);

            Property(e => e.INTERESTRATE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
