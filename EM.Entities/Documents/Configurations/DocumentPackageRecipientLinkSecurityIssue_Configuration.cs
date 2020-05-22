using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkSecurityIssue_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkSecurityIssue>
    {
        public DocumentPackageRecipientLinkSecurityIssue_Configuration()
        {
            HasRequired(x => x.BS__EMS_SECURITY_ISSUE).WithMany().HasForeignKey(x => x.SECURITYISSUEID);
            Property(x => x.SECURITYISSUEID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
