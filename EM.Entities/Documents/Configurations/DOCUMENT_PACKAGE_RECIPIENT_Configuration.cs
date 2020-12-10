using EM.DTO.Documents.Enums;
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
            Ignore(x => x.RecipientType);
            Property(x => x.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPACKAGERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.RecipientAuth).HasColumnName("DOCUMENTRECIPIENTAUTHID");
            Property(x => x.RecipientRole).HasColumnName("DOCUMENTRECIPIENTROLEID");
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);
            Property(x => x.RECIPIENTINDEX).HasPrecision(38, 0);
            Property(x => x.SIGNORDER).HasPrecision(38, 0);
            HasIndex(x => new { x.DOCUMENTPACKAGEID, x.RECIPIENTINDEX }).IsUnique();

            Map<DocumentPackageRecipientCompanyContact>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)RecipientType.CompanyContact).HasColumnType("int");
            });
            Map<DocumentPackageRecipientDynamic>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)RecipientType.Dynamic).HasColumnType("int");
            });
            Map<DocumentPackageRecipientEquityHolder>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)RecipientType.EquityHolder).HasColumnType("int");
            });
        }
    }
}
