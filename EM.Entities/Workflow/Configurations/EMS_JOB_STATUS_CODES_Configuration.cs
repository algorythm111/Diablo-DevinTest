using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_STATUS_CODES_Configuration : EntityTypeConfiguration<EMS_JOB_STATUS_CODES>
    {
        public EMS_JOB_STATUS_CODES_Configuration()
        {
            Property(e => e.JOBSTATUS)
                .IsUnicode(false);

            Property(e => e.JOBSTATUSDESCR)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
