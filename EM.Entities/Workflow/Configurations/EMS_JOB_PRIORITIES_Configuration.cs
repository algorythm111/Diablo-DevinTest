using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_PRIORITIES_Configuration : EntityTypeConfiguration<EMS_JOB_PRIORITIES>
    {
        public EMS_JOB_PRIORITIES_Configuration()
        {
            Property(e => e.JOBPRIORITY)
                .HasPrecision(38, 0);

            Property(e => e.JOBPRIORITYDESCR)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_REPORT_BATCH_SCHEDULE)
                .WithRequired(e => e.EMS_JOB_PRIORITIES)
                .HasForeignKey(e => e.BATCHPRIORITY);
        }
    }
}
