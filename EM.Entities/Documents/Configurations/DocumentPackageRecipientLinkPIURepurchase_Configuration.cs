using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkPIURepurchase_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkPIURepurchase>
    {
        public DocumentPackageRecipientLinkPIURepurchase_Configuration()
        {
            HasRequired(x => x.EMS_STOCK_REPURCHASE).WithMany().HasForeignKey(x => x.STOCKREPURCHASEID);
            Property(x => x.STOCKREPURCHASEID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
