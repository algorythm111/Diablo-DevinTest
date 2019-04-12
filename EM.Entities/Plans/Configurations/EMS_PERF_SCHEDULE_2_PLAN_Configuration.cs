using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PERF_SCHEDULE_2_PLAN_Configuration : EntityTypeConfiguration<EMS_PERF_SCHEDULE_2_PLAN>
    {
        public EMS_PERF_SCHEDULE_2_PLAN_Configuration()
        {
            Property(e => e.PERFSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
