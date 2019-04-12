using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.SchemaProperties.Configurations
{
    public class EMS_SCHEMA_PROPERTY_MAST_NAME_Configuration : EntityTypeConfiguration<EMS_SCHEMA_PROPERTY_MAST_NAME>
    {
        public EMS_SCHEMA_PROPERTY_MAST_NAME_Configuration()
        {
            Property(e => e.SCHEMAPROPERTYNAMEID)
                .HasPrecision(38, 0);

            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.DEFAULTVALUE)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            HasMany(e => e.EMS_SCHEMA_PROPERTY_MAST_VALUE)
                .WithRequired(e => e.EMS_SCHEMA_PROPERTY_MAST_NAME)
                .WillCascadeOnDelete(false);
        }
    }
}
