using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_CONFIGURATION_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_CONFIGURATION>
    {
        public EMS_WORKFLOW_CONFIGURATION_Configuration()
        {
            Property(e => e.CONFIGURATIONID)
                .HasPrecision(38, 0);
            Property(e => e.SMTP_SERVER)
                .IsUnicode(false);
            Property(e => e.USERNAME)
                .IsUnicode(false);
            Property(e => e.PASSWORD)
                .IsUnicode(false);
            Property(e => e.STATUSCODE)
                .IsFixedLength()
                .IsUnicode(false);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
