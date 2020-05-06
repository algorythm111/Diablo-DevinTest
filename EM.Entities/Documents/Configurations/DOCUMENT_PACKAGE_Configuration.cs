using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PACKAGE_Configuration : EntityTypeConfiguration<DOCUMENT_PACKAGE>
    {
        public DOCUMENT_PACKAGE_Configuration()
        {
            ToTable("DOCUMENT_PACKAGE");
            HasKey(x => x.DOCUMENTPACKAGEID);
            HasRequired(x => x.BS__EMS_COMPANY).WithMany();
            HasOptional(x => x.BS__LOOKUP_VALUE_ExercisePackageCode).WithMany().HasForeignKey(x => x.EXERCISEPACKAGECODEID);
            HasOptional(x => x.BS__LOOKUP_VALUE_GrantPackageCode).WithMany().HasForeignKey(x => x.GRANTPACKAGECODEID);
            Property(e => e.COMPANYID).HasPrecision(38, 0);
            Property(e => e.DESCRIPTION).IsUnicode(false).HasMaxLength(256);
            Property(e => e.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(e => e.EXERCISEPACKAGECODEID).HasPrecision(38, 0);
            Property(e => e.GRANTPACKAGECODEID).HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID).HasPrecision(38, 0);
            Property(e => e.NAME).IsRequired().IsUnicode(false).HasMaxLength(100);
        }
    }
}
