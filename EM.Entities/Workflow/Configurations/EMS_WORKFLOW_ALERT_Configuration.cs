using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_ALERT_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_ALERT>
    {
        public EMS_WORKFLOW_ALERT_Configuration()
        {
            Property(e => e.WORKFLOWALERTID)
                .HasPrecision(38, 0);
            Property(e => e.WORKFLOWALERTTYPEID)
                .HasPrecision(38, 0);
            Property(e => e.WORKFLOWALERTMESSAGE)
                .IsUnicode(false);
            Property(e => e.WORKFLOWALERTRESPONSETYPEID)
                .HasPrecision(38, 0);
            Property(e => e.USERID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
