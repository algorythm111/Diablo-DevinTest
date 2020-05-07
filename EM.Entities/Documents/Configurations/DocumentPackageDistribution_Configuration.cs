using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageDistribution_Configuration : EntityTypeConfiguration<DocumentPackageDistribution>
    {
        public DocumentPackageDistribution_Configuration()
        {
            Property(x => x.DESCRIPTION).HasColumnName("DESCRIPTION").IsUnicode(false).HasMaxLength(256);
            Property(x => x.NAME).HasColumnName("NAME").IsRequired().IsUnicode(false).HasMaxLength(100);
        }
    }
}
