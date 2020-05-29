using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientEquityHolder_Configuration : EntityTypeConfiguration<DocumentPackageRecipientEquityHolder>
    {
        public DocumentPackageRecipientEquityHolder_Configuration()
        {
            HasRequired(x => x.EMS_EQUITYHOLDER).WithMany().HasForeignKey(x => x.EQUITYHOLDERID);
            Property(x => x.EQUITYHOLDERID).HasPrecision(38, 0);
        }
    }
}
