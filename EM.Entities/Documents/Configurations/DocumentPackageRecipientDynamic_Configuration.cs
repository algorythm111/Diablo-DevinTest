using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientDynamic_Configuration : EntityTypeConfiguration<DocumentPackageRecipientDynamic>
    {
        public DocumentPackageRecipientDynamic_Configuration()
        {
            Property(x => x.RecipientDynamicType).HasColumnName("DOCUMENTRCPTDYNAMICTYPEID");
        }
    }
}
