using EM.Entities.Documents.Enums;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PKG_RCPT_LINK_Configuration : EntityTypeConfiguration<DOCUMENT_PKG_RCPT_LINK>
    {
        public DOCUMENT_PKG_RCPT_LINK_Configuration()
        {
            ToTable("DOCUMENT_PKG_RCPT_LINK");
            HasKey(x => x.DOCUMENTPKGRCPTLINKID);
            HasRequired(x => x.DocumentPackageRecipentDynamic)
                .WithMany(x => x.DOCUMENT_PKG_RCPT_LINKS)
                .HasForeignKey(x => x.DOCUMENTPACKAGERECIPIENTID);
            Ignore(x => x.DocumentRecipientLinkType);
            Property(x => x.DOCUMENTPACKAGERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPKGRCPTLINKID).HasPrecision(38, 0);
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);

            Map<DocumentPackageRecipientLinkCompanyContact>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.CompanyContact).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkDistributionGroup>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.DistributionGroup).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkEquityHolder>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.EquityHolder).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkExercise>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.Exercise).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkGrantPackageCode>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.GrantPackageCode).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkPlan>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.Plan).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkRsAward>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.RsAward).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkSecurity>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.Security).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkSecurityIssue>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.SecurityIssue).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkSeedCapitalIssue>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.SeedCapitalIssue).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkStockOption>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)DocumentRecipientLinkType.StockOption).HasColumnType("int");
            });
        }
    }
}
