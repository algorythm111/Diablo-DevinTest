using EM.DTO.Documents.Enums;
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
            Ignore(x => x.RecipientLinkType);
            Property(x => x.DOCUMENTPACKAGERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPKGRCPTLINKID).HasPrecision(38, 0);
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);

            Map<DocumentPackageRecipientLinkBeneficiary>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.Beneficiary).HasColumnType("int");
            }); 
            Map<DocumentPackageRecipientLinkCompanyContact>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.CompanyContact).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkDistributionGroup>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.DistributionGroup).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkEquityHolder>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.EquityHolder).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkExercise>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.Exercise).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkGrantPackageCode>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.GrantPackageCode).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkPIURepurchase>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.PIURepurchase).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkPlan>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.Plan).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkRsAward>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.RsAward).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkRsEvent>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.RsEvent).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkSecurity>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.Security).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkSecurityIssue>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.SecurityIssue).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkSeedCapitalIssue>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.SeedCapitalIssue).HasColumnType("int");
            });
            Map<DocumentPackageRecipientLinkStockOption>(x =>
            {
                x.ToTable("DOCUMENT_PKG_RCPT_LINK");
                x.Requires("DOCUMENTRECIPIENTLINKTYPEID").HasValue((int)RecipientLinkType.StockOption).HasColumnType("int");
            });
        }
    }
}
