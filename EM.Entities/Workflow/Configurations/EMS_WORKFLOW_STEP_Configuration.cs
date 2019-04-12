using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_STEP_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_STEP>
    {
        public EMS_WORKFLOW_STEP_Configuration()
        {
            
                Property(e => e.WORKFLOWSTEPID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SEQUENCENO)
                .HasPrecision(38, 0);

            
                Property(e => e.PARENTWORKFLOWITEMID)
                .HasPrecision(38, 0);

            
                Property(e => e.CHILDWORKFLOWITEMID)
                .HasPrecision(38, 0);

            
                Property(e => e.PROCESSIMMEDIATELYFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
