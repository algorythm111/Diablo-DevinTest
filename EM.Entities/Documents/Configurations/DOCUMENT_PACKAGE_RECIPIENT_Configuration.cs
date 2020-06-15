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
            //this.HasMany(x => x.DOCUMENT_ENVELOPE_RCPT_LINKS).WithRequired(x => x.DOCUMENT_PACKAGE_RECIPIENT).HasForeignKey(x => x.DOCUMENTPACKAGERECIPIENTID);
            Ignore(x => x.DocumentRecipientType);
            Property(x => x.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPACKAGERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.DocumentRecipientAuth).HasColumnName("DOCUMENTRECIPIENTAUTHID");
            Property(x => x.DocumentRecipientRole).HasColumnName("DOCUMENTRECIPIENTROLEID");
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);
            Property(x => x.RECIPIENTINDEX).HasPrecision(38, 0);
            Property(x => x.SIGNORDER).HasPrecision(38, 0);
            HasIndex(x => new { x.DOCUMENTPACKAGEID, x.RECIPIENTINDEX }).IsUnique();

            Map<DocumentPackageRecipientCompanyContact>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.CompanyContact).HasColumnType("int");
            });
            Map<DocumentPackageRecipientDynamic>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.Dynamic).HasColumnType("int");
            });
            Map<DocumentPackageRecipientEquityHolder>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
                x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.EquityHolder).HasColumnType("int");
            });
            //Map<DocumentPackageRecipentLinkedEquityHolders>(x =>
            //{
            //    x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
            //    x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.Dynamic).HasColumnType("int");
            //    x.Requires("DOCUMENTRCPTDYNAMICTYPEID").HasValue((int)DocumentRecipientDynamicType.LinkedEquityHolders).HasColumnType("int").IsRequired();
            //});
            //Map<DocumentPackageRecipentLinkedGrants>(x =>
            //{
            //    x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
            //    x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.Dynamic).HasColumnType("int");
            //    x.Requires("DOCUMENTRCPTDYNAMICTYPEID").HasValue((int)DocumentRecipientDynamicType.LinkedGrants).HasColumnType("int").IsRequired();
            //});
            //Map<DocumentPackageRecipentLinkedPlans>(x =>
            //{
            //    x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
            //    x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.Dynamic).HasColumnType("int");
            //    x.Requires("DOCUMENTRCPTDYNAMICTYPEID").HasValue((int)DocumentRecipientDynamicType.LinkedPlans).HasColumnType("int").IsRequired();
            //});
            //Map<DocumentPackageRecipentLinkedRsAwards>(x =>
            //{
            //    x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
            //    x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.Dynamic).HasColumnType("int");
            //    x.Requires("DOCUMENTRCPTDYNAMICTYPEID").HasValue((int)DocumentRecipientDynamicType.LinkedRsAwards).HasColumnType("int").IsRequired();
            //});
            //Map<DocumentPackageRecipentLinkedSecurities>(x =>
            //{
            //    x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
            //    x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.Dynamic).HasColumnType("int");
            //    x.Requires("DOCUMENTRCPTDYNAMICTYPEID").HasValue((int)DocumentRecipientDynamicType.LinkedSecurities).HasColumnType("int").IsRequired();
            //});
            //Map<DocumentPackageRecipentLinkedSecurityIssues>(x =>
            //{
            //    x.ToTable("DOCUMENT_PACKAGE_RECIPIENT");
            //    x.Requires("DOCUMENTRECIPIENTTYPEID").HasValue((int)DocumentRecipientType.Dynamic).HasColumnType("int");
            //    x.Requires("DOCUMENTRCPTDYNAMICTYPEID").HasValue((int)DocumentRecipientDynamicType.LinkedSecurityIssues).HasColumnType("int").IsRequired();
            //});
        }
    }
}
