using EM.Entities.Documents.Enums;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PACKAGE_LINK_Configuration : EntityTypeConfiguration<DOCUMENT_PACKAGE_LINK>
    {
        public DOCUMENT_PACKAGE_LINK_Configuration()
        {
            ToTable("DOCUMENT_PACKAGE_LINK");
            HasKey(x => x.DOCUMENTPACKAGELINKID);
            HasRequired(x => x.DOCUMENT_PACKAGE).WithMany(x => x.DOCUMENT_PACKAGE_LINKS);
            Ignore(x => x.DocumentPackageLinkType);
            Property(e => e.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTPACKAGELINKID).HasPrecision(38, 0);
            //Property(e => e.ENTITYLINKID).HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID).HasPrecision(38, 0);

            Map<DocumentPackageGrant>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.Grant).HasColumnType("int");
            });
            Map<DocumentPackageEquityHolder>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.EquityHolder).HasColumnType("int");
            });
        }
    }
}
