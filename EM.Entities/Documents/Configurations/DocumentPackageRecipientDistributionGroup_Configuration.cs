using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientDistributionGroup_Configuration : EntityTypeConfiguration<DocumentPackageRecipientDistributionGroup>
    {
        public DocumentPackageRecipientDistributionGroup_Configuration()
        {
            HasRequired(x => x.BS__LOOKUP_VALUE_DistributionGroup).WithMany().HasForeignKey(x => x.DISTRIBUTIONGROUPID);
            Property(x => x.DISTRIBUTIONGROUPID).HasPrecision(38, 0);
        }
    }
}
