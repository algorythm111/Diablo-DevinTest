using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientCompanyContact_Configuration : EntityTypeConfiguration<DocumentPackageRecipientCompanyContact>
    {
        public DocumentPackageRecipientCompanyContact_Configuration()
        {
            HasRequired(x => x.COMPANY_CONTACT).WithMany(x => x.DocumentPackageRecipentCompanyContacts).HasForeignKey(x => x.COMPANYCONTACTID);
            Property(x => x.COMPANYCONTACTID).HasPrecision(38, 0);
        }
    }
}
