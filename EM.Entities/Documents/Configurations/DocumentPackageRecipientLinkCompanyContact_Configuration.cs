using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkCompanyContact_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkCompanyContact>
    {
        public DocumentPackageRecipientLinkCompanyContact_Configuration()
        {
            HasRequired(x => x.COMPANY_CONTACT).WithMany().HasForeignKey(x => x.COMPANYCONTACTID);
            Property(x => x.COMPANYCONTACTID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
