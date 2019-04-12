using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_LTEIP_AWARD_PAYOUT_Configuration : EntityTypeConfiguration<EMS_LTEIP_AWARD_PAYOUT>
    {
        public EMS_LTEIP_AWARD_PAYOUT_Configuration()
        {
            Property(e => e.LTEIPAWARDPAYOUTID)
                .HasPrecision(38, 0);

            Property(e => e.LTEIPAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.LTEIPPLANPAYOUTID)
                .HasPrecision(38, 0);

            Property(e => e.SECURITYISSUEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.SHARESAWARDED)
                .HasPrecision(38, 0);

            Property(e => e.CASHTAKEN)
                .HasPrecision(38, 0);
        }
    }
}
