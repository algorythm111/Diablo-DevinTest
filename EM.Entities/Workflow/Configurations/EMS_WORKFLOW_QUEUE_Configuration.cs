using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_QUEUE_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_QUEUE>
    {
        public EMS_WORKFLOW_QUEUE_Configuration()
        {
            
                Property(e => e.WORKFLOWQUEUEID)
                .HasPrecision(38, 0);

            
                Property(e => e.WORKFLOWTYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.WORKFLOWITEMID)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUSCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTOUPDATESTATUSCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DAYSBEFOREEVENT)
                .HasPrecision(38, 0);
        }
    }
}
