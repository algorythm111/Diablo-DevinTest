using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageLinkGrant_Configuration : EntityTypeConfiguration<DocumentPackageLinkGrant>
    {
        public DocumentPackageLinkGrant_Configuration()
        {
            HasRequired(x => x.BS__EMS_OPTION_GRANT).WithMany().HasForeignKey(x => x.GRANTID);
            Property(x => x.GRANTID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
