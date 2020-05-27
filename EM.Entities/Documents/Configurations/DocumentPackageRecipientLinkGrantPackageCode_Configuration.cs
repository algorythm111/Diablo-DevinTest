using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkGrantPackageCode_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkGrantPackageCode>
    {
        public DocumentPackageRecipientLinkGrantPackageCode_Configuration()
        {
            HasRequired(x => x.BS__LOOKUP_VALUE_GrantPackageCode).WithMany().HasForeignKey(x => x.GRANTPACKAGECODEID);
            Property(x => x.GRANTPACKAGECODEID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
