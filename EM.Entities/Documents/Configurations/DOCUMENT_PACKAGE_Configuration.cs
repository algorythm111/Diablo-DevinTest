using EM.Entities.Documents.Enums;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PACKAGE_Configuration : EntityTypeConfiguration<DOCUMENT_PACKAGE>
    {
        public DOCUMENT_PACKAGE_Configuration()
        {
            ToTable("DOCUMENT_PACKAGE");
            HasKey(x => x.DOCUMENTPACKAGEID);
            HasRequired(x => x.BS__EMS_COMPANY).WithMany().HasForeignKey(x => x.COMPANYID);
            HasOptional(x => x.DOCUMENT_PACKAGE_RELEASE).WithMany().HasForeignKey(x => x.DOCUMENTPACKAGERELEASEID);
            Ignore(x => x.DocumentPackageType);
            Property(x => x.COMPANYID).HasPrecision(38, 0);
            Property(x => x.DESCRIPTION).IsUnicode(false).HasMaxLength(256);
            Property(x => x.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);
            Property(x => x.NAME).IsRequired().IsUnicode(false).HasMaxLength(100);
            Property(x => x.ISDELETED).HasMaxLength(1);
            Property(x => x.DOCUMENTPACKAGERELEASEID).HasPrecision(38, 0);

            Map<DocumentPackageDistribution>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)DocumentPackageType.Distribution).HasColumnType("int");
            });
            Map<DocumentPackageExerciseAcceptance>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)DocumentPackageType.ExerciseAcceptance).HasColumnType("int");
            });
            Map<DocumentPackageGrantAcceptance>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)DocumentPackageType.GrantAcceptance).HasColumnType("int");
            });
            Map<DocumentPackageSecurityCertificate>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)DocumentPackageType.SecurityCertificate).HasColumnType("int");
            });
            Map<DocumentPackageSeedCapitalAcceptance>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)DocumentPackageType.SeedCapitalAcceptance).HasColumnType("int");
            });
            Map<DocumentPackageSignature>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)DocumentPackageType.Signature).HasColumnType("int");
            });
        }
    }
}
