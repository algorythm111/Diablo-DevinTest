using EM.Entities.Documents.Enums;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PACKAGE_RECIPIENT_Configuration : EntityTypeConfiguration<DOCUMENT_PACKAGE_RECIPIENT>
    {
        public DOCUMENT_PACKAGE_RECIPIENT_Configuration()
        {
            ToTable("DOCUMENT_PACKAGE_RECIPIENT");
            HasKey(x => x.DOCUMENTPACKAGERECIPIENTID);
            HasRequired(x => x.DOCUMENT_PACKAGE).WithMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS).HasForeignKey(x => x.DOCUMENTPACKAGEID);
            Ignore(x => x.DocumentRecipientType);
            Property(x => x.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPACKAGERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.DocumentRecipientAuth).HasColumnName("DOCUMENTRECIPIENTAUTHID");
            Property(x => x.DocumentRecipientRole).HasColumnName("DOCUMENTRECIPIENTROLEID");
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);
            Property(x => x.ORDINAL).HasPrecision(38, 0);

            Map<DocumentPackageRecipentCompanyContact>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.CompanyContact).HasColumnType("int");
            });
            Map<DocumentPackageRecipentDistributionGroup>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.DistributionGroup).HasColumnType("int");
            });
            Map<DocumentPackageRecipentEquityHolder>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.EquityHolder).HasColumnType("int");
            });
        }
    }
}
