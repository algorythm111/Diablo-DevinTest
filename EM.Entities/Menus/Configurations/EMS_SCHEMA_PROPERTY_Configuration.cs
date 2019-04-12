using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Menus.Configurations
{
    public class EMS_SCHEMA_PROPERTY_Configuration : EntityTypeConfiguration<EMS_SCHEMA_PROPERTY>
    {
        public EMS_SCHEMA_PROPERTY_Configuration()
        {
            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.VALUE)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);
        }
    }
}
