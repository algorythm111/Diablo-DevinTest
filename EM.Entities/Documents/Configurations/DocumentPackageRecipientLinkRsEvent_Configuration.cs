using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkRsEvent_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkRsEvent>
    {
        public DocumentPackageRecipientLinkRsEvent_Configuration()
        {
            HasRequired(x => x.EMS_RS_TAXABLE_EVENT).WithMany().HasForeignKey(x => x.RSTAXABLEEVENTID);
            Property(x => x.RSTAXABLEEVENTID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
