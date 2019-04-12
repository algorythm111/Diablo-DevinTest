using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_LTEIP_PLAN_Configuration : EntityTypeConfiguration<EMS_LTEIP_PLAN>
    {
        public EMS_LTEIP_PLAN_Configuration()
        {
            
                Property(e => e.LTEIPPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.PLANNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.PLANNAME)
                .IsUnicode(false);

            
                Property(e => e.PERFORMANCEPERIODYEARS)
                .HasPrecision(38, 0);

            
                Property(e => e.PAYOUTPERIODYEARS)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.EMS_LTEIP_PERF_PERIOD)
                .WithOptional(e => e.EMS_LTEIP_PLAN)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_LTEIP_PLAN_PAYOUT)
                .WithOptional(e => e.EMS_LTEIP_PLAN)
                .WillCascadeOnDelete();
        }
    }
}
