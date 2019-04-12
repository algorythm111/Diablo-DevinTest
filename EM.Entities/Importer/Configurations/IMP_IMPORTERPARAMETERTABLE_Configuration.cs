using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_IMPORTERPARAMETERTABLE_Configuration : EntityTypeConfiguration<IMP_IMPORTERPARAMETERTABLE>
    {
        public IMP_IMPORTERPARAMETERTABLE_Configuration()
        {
            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.VALUE)
                .IsUnicode(false);

            Property(e => e.COMMENTS)
                .IsUnicode(false);

            Property(e => e.SERVICENAME)
                .IsUnicode(false);

            Property(e => e.MACHINENAME)
                .IsUnicode(false);
        }
    }
}
