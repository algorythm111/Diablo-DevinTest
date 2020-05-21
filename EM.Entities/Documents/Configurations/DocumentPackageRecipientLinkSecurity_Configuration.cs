using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkSecurity_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkSecurity>
    {
        public DocumentPackageRecipientLinkSecurity_Configuration()
        {
            HasRequired(x => x.BS__EMS_SECURITIES).WithMany().HasForeignKey(x => x.SECURITYID);
            Property(x => x.SECURITYID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
