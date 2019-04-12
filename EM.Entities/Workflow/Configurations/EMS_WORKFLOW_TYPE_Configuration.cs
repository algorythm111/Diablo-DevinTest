using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_TYPE_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_TYPE>
    {
        public EMS_WORKFLOW_TYPE_Configuration()
        {
            Property(e => e.WORKFLOWTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.WORKFLOWTYPE)
                .IsUnicode(false);
        }
    }
}
