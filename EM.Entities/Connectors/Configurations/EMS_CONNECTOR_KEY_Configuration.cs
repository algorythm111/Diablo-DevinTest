using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_KEY_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_KEY>
    {
        public EMS_CONNECTOR_KEY_Configuration()
        {
            Property(e => e.CONNECTORKEYID)
                .HasPrecision(38, 0);

            Property(e => e.CONNECTORID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODIFIEDUSER)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_CONNECTOR_GRANT_PROP)
                .WithRequired(e => e.EMS_CONNECTOR_KEY)
                .WillCascadeOnDelete(false);
        }
    }
}
