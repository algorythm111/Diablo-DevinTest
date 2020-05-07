using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageSeedCapitalAcceptance_Configuration : EntityTypeConfiguration<DocumentPackageSeedCapitalAcceptance>
    {
        public DocumentPackageSeedCapitalAcceptance_Configuration()
        {
            Property(x => x.DESCRIPTION).HasColumnName("DESCRIPTION").IsUnicode(false).HasMaxLength(256);
            Property(x => x.NAME).HasColumnName("NAME").IsRequired().IsUnicode(false).HasMaxLength(100);
        }
    }
}
