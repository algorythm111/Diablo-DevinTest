using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_SCH_FREQUENCY_TYPE_Configuration : EntityTypeConfiguration<EMS_JOB_SCH_FREQUENCY_TYPE>
    {
        public EMS_JOB_SCH_FREQUENCY_TYPE_Configuration()
        {
            Property(e => e.FREQUENCYTYPE)
                .HasPrecision(38, 0);

            Property(e => e.FREQUENCYTYPEDESCR)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
