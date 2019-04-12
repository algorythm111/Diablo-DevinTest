using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_PARMS_Configuration : EntityTypeConfiguration<EMS_JOB_PARMS>
    {
        public EMS_JOB_PARMS_Configuration()
        {
            Property(e => e.JOBID)
                .HasPrecision(38, 0);

            Property(e => e.PARAMCODE)
                .IsUnicode(false);

            Property(e => e.PARAMVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
