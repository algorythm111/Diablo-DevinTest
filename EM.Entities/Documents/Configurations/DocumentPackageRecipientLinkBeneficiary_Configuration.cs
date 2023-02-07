using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkBeneficiary_Configuration
        : EntityTypeConfiguration<DocumentPackageRecipientLinkBeneficiary>
    {
        public DocumentPackageRecipientLinkBeneficiary_Configuration()
        {
            HasRequired(x => x.LOOKUP_VALUE)
                .WithMany()
                .HasForeignKey(x => x.LOOKUPID);

            Property(x => x.LOOKUPID)
                .HasPrecision(38, 0)
                .HasColumnName("ENTITYLINKID");
        }
    }
}
