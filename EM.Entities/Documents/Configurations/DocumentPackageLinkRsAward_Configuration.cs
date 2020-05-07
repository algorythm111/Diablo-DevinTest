using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageLinkRsAward_Configuration : EntityTypeConfiguration<DocumentPackageLinkRsAward>
    {
        public DocumentPackageLinkRsAward_Configuration()
        {
            HasRequired(x => x.EMS_RS_AWARD).WithMany().HasForeignKey(x => x.RSAWARDID);
            Property(x => x.RSAWARDID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
