using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipentDistributionGroup_Configuration : EntityTypeConfiguration<DocumentPackageRecipentDistributionGroup>
    {
        public DocumentPackageRecipentDistributionGroup_Configuration()
        {
            HasRequired(x => x.BS__LOOKUP_VALUE_DistributionGroup).WithMany().HasForeignKey(x => x.DISTRIBUTIONGROUPID);
            Property(x => x.DISTRIBUTIONGROUPID).HasPrecision(38, 0);
        }
    }
}
