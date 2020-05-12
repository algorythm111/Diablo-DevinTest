using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkEquityHolder_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkEquityHolder>
    {
        public DocumentPackageRecipientLinkEquityHolder_Configuration()
        {
            HasRequired(x => x.EMS_EQUITYHOLDER).WithMany().HasForeignKey(x => x.EQUITYHOLDERID);
            Property(x => x.EQUITYHOLDERID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
