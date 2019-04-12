using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_LTEIP_PLAN_PAYOUT_Configuration : EntityTypeConfiguration<EMS_LTEIP_PLAN_PAYOUT>
    {
        public EMS_LTEIP_PLAN_PAYOUT_Configuration()
        {
            Property(e => e.LTEIPPLANPAYOUTID)
                .HasPrecision(38, 0);

            Property(e => e.LTEIPPLANID)
                .HasPrecision(38, 0);

            Property(e => e.PAYOUTYEAR)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_LTEIP_AWARD_PAYOUT)
                .WithOptional(e => e.EMS_LTEIP_PLAN_PAYOUT)
                .WillCascadeOnDelete();
        }
    }
}
