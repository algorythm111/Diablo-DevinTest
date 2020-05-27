using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageDistribution_Configuration : EntityTypeConfiguration<DocumentPackageDistribution>
    {
        public DocumentPackageDistribution_Configuration()
        {
            Property(x => x.PUBLICTOPARTICIPANTPORTAL).IsUnicode(false).IsRequired().IsFixedLength().HasMaxLength(1);
        }
    }
}
