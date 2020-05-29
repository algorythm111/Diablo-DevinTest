using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkPlan_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkPlan>
    {
        public DocumentPackageRecipientLinkPlan_Configuration()
        {
            HasRequired(x => x.BS__EMS_STOCK_OPTION_PLAN).WithMany().HasForeignKey(x => x.STOCKOPTIONPLANID);
            Property(x => x.STOCKOPTIONPLANID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
