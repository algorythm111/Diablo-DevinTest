using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.SchemaProperties.Configurations
{
    public class EMS_SCHEMA_PROPERTY_MAST_VALUE_Configuration : EntityTypeConfiguration<EMS_SCHEMA_PROPERTY_MAST_VALUE>
    {
        public EMS_SCHEMA_PROPERTY_MAST_VALUE_Configuration()
        {
            Property(e => e.SCHEMAPROPERTYVALUEID)
                .HasPrecision(38, 0);

            Property(e => e.SCHEMAPROPERTYNAMEID)
                .HasPrecision(38, 0);

            Property(e => e.VALUE)
                .IsUnicode(false);

            Property(e => e.SCHEMANAME)
                .IsUnicode(false);
        }
    }
}
