using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageGrant_Configuration : EntityTypeConfiguration<DocumentPackageGrant>
    {
        public DocumentPackageGrant_Configuration()
        {
            HasRequired(x => x.BS__EMS_OPTION_GRANT).WithMany();
            //Ignore(x => x.DOCUMENTPACKAGELINKTYPEID);
            Property(e => e.GRANTID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
