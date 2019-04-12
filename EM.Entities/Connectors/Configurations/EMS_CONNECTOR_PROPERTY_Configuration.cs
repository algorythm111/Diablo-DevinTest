using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_PROPERTY_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_PROPERTY>
    {
        public EMS_CONNECTOR_PROPERTY_Configuration()
        {
            Property(e => e.ID)
                .HasPrecision(38, 0);
            Property(e => e.CONNECTORID)
                .HasPrecision(38, 0);
            Property(e => e.KEY)
                .IsUnicode(false);
            Property(e => e.VALUE)
                .IsUnicode(false);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
