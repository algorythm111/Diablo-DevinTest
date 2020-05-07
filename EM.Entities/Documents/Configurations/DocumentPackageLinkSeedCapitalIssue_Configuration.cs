using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageLinkSeedCapitalIssue_Configuration : EntityTypeConfiguration<DocumentPackageLinkSeedCapitalIssue>
    {
        public DocumentPackageLinkSeedCapitalIssue_Configuration()
        {
            HasRequired(x => x.EMS_SEEDCAPITAL_SECURITY_ISSUE).WithMany().HasForeignKey(x => x.SEEDCAPITALISSUANCEID);
            Property(x => x.SEEDCAPITALISSUANCEID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
