using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_EMAIL_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_EMAIL>
    {
        public EMS_WORKFLOW_EMAIL_Configuration()
        {
            
                Property(e => e.EMAILID)
                .HasPrecision(38, 0);

            
                Property(e => e.EMAILTO)
                .IsUnicode(false);

            
                Property(e => e.EMAILFROM)
                .IsUnicode(false);

            
                Property(e => e.EMAILSUBJECT)
                .IsUnicode(false);

            
                Property(e => e.EMAILBODYTEXT)
                .IsUnicode(false);

            
                Property(e => e.EMAILBODYHTML)
                .IsUnicode(false);

            
                Property(e => e.SMTPHOSTNAME)
                .IsUnicode(false);

            
                Property(e => e.SMTPPORTNUM)
                .IsUnicode(false);

            
                Property(e => e.SENDATTEMPTS)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUSCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.WORKFLOWQUEUEID)
                .HasPrecision(38, 0);

            
                Property(e => e.HASBEENREAD)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MESSAGETYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHORTMESSAGE)
                .IsUnicode(false);

            
                Property(e => e.URL)
                .IsUnicode(false);
        }
    }
}
