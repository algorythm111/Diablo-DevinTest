using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_TYPES_Configuration : EntityTypeConfiguration<EMS_JOB_TYPES>
    {
        public EMS_JOB_TYPES_Configuration()
        {
            Property(e => e.JOBTYPE)
                .HasPrecision(38, 0);

            Property(e => e.JOBTYPEDESCR)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_APP_SERVICE_REGISTRY)
                .WithRequired(e => e.EMS_JOB_TYPES)
                .WillCascadeOnDelete(false);

        }
    }
}
