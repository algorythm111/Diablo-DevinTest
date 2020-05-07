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
            HasRequired(x => x.DOCUMENT_PACKAGE).WithMany(x => x.DOCUMENT_PACKAGE_LINKS).HasForeignKey(x => x.DOCUMENTPACKAGEID);
            Ignore(x => x.DocumentPackageLinkType);
            Property(x => x.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPACKAGELINKID).HasPrecision(38, 0);
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);

            Map<DocumentPackageLinkEquityHolder>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.EquityHolder).HasColumnType("int");
            });
            Map<DocumentPackageLinkGrant>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.Grant).HasColumnType("int");
            });
            Map<DocumentPackageLinkPlan>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.Plan).HasColumnType("int");
            });
            Map<DocumentPackageLinkRsAward>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.RsAward).HasColumnType("int");
            });
            Map<DocumentPackageLinkSecurity>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.Security).HasColumnType("int");
            });
            Map<DocumentPackageLinkSecurityIssue>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.SecurityIssue).HasColumnType("int");
            });
            Map<DocumentPackageLinkSeedCapitalIssue>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_LINK");
                x.Requires("DOCUMENTPACKAGELINKTYPEID").HasValue((int)DocumentPackageLinkType.SeedCapitalIssue).HasColumnType("int");
            });
        }
    }
}
