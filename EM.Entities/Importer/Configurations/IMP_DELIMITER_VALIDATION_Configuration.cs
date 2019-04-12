using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_DELIMITER_VALIDATION_Configuration : EntityTypeConfiguration<IMP_DELIMITER_VALIDATION>
    {
        public IMP_DELIMITER_VALIDATION_Configuration()
        {
            Property(e => e.DELIMITER)
                .IsUnicode(false);

            Property(e => e.DELIMITER_TRANSLATION)
                .IsUnicode(false);

            Property(e => e.IMPORTER_TRANSLATION)
                .IsUnicode(false);
        }
    }
}
