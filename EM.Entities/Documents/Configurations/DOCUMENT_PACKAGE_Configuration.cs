using EM.BusinessLogic.Documents.Enums;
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
            Ignore(x => x.PackageType);
            Property(x => x.COMPANYID).HasPrecision(38, 0);
            Property(x => x.DESCRIPTION).IsUnicode(false).HasMaxLength(256);
            Property(x => x.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);
            Property(x => x.NAME).IsRequired().IsUnicode(false).HasMaxLength(100);
            Property(x => x.ISDELETED).HasMaxLength(1);

            Map<DocumentPackageDistribution>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)PackageType.Distribution).HasColumnType("int");
            });
            Map<DocumentPackageExerciseAgreement>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)PackageType.ExerciseAgreement).HasColumnType("int");
            });
            Map<DocumentPackageGrantAcceptance>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)PackageType.GrantAcceptance).HasColumnType("int");
            });
            Map<DocumentPackageCertificateRepresentation>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)PackageType.CertificateRepresentation).HasColumnType("int");
            });
            Map<DocumentPackageSeedCapitalAcceptance>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)PackageType.SeedCapitalAcceptance).HasColumnType("int");
            });
            Map<DocumentPackageSignature>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)PackageType.Signature).HasColumnType("int");
            });
            Map<DocumentPackageStandAlone>(x =>
            {
                x.ToTable("DOCUMENT_PACKAGE");
                x.Requires("DOCUMENTPACKAGETYPEID").HasValue((int)PackageType.StandAlone).HasColumnType("int");
            });
        }
    }
}
