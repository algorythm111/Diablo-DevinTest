using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_QUEUE_LOG_Configuration : EntityTypeConfiguration<EMS_JOB_QUEUE_LOG>
    {
        public EMS_JOB_QUEUE_LOG_Configuration()
        {
            Property(e => e.JOBID)
                .HasPrecision(38, 0);

            Property(e => e.TASKTYPE)
                .HasPrecision(38, 0);

            Property(e => e.TASKSTATUS)
                .IsUnicode(false);

            Property(e => e.MSG)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
