using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipentEquityHolder_Configuration : EntityTypeConfiguration<DocumentPackageRecipentEquityHolder>
    {
        public DocumentPackageRecipentEquityHolder_Configuration()
        {
            HasRequired(x => x.EMS_EQUITYHOLDER).WithMany().HasForeignKey(x => x.EQUITYHOLDERID);
            Property(x => x.EQUITYHOLDERID).HasPrecision(38, 0);
        }
    }
}
