using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkDistributionGroup_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkDistributionGroup  >
    {
        public DocumentPackageRecipientLinkDistributionGroup_Configuration()
        {
            HasRequired(x => x.DISTRIBUTIONGROUP).WithMany().HasForeignKey(x => x.DISTRIBUTIONGROUPLOOKUPID);
            Property(x => x.DISTRIBUTIONGROUPLOOKUPID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
