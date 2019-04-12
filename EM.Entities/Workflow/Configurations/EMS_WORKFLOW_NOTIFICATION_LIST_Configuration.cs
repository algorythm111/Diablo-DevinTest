using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_NOTIFICATION_LIST_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_NOTIFICATION_LIST>
    {
        public EMS_WORKFLOW_NOTIFICATION_LIST_Configuration()
        {
            
                Property(e => e.LISTID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.ITEMCODEID)
                .HasPrecision(38, 0);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.EMAILADDRESS)
                .IsUnicode(false);

            
                Property(e => e.NOTIFICATIONID)
                .HasPrecision(38, 0);
        }
    }
}
