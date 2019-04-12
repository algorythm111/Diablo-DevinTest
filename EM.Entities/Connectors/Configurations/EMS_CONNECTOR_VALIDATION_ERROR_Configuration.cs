using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_VALIDATION_ERROR_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_VALIDATION_ERROR>
    {
        public EMS_CONNECTOR_VALIDATION_ERROR_Configuration()
        {

            Property(e => e.VALIDATIONID)
                .HasPrecision(38, 0);

            Property(e => e.TRANSFERQUEUEID)
                .HasPrecision(38, 0);

            Property(e => e.KEYNAME)
                .IsUnicode(false);

            Property(e => e.KEYVALUE)
                .IsUnicode(false);

            Property(e => e.MESSAGE)
                .IsUnicode(false);

            Property(e => e.SEVERITY)
                .IsUnicode(false);
        }
    }
}
