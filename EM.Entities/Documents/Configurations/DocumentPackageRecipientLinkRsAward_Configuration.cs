using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkRsAward_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkRsAward>
    {
        public DocumentPackageRecipientLinkRsAward_Configuration()
        {
            HasRequired(x => x.EMS_RS_AWARD).WithMany().HasForeignKey(x => x.RSAWARDID);
            Property(x => x.RSAWARDID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
