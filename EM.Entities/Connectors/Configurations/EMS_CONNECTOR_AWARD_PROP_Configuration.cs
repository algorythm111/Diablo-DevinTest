using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_AWARD_PROP_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_AWARD_PROP>
    {
        public EMS_CONNECTOR_AWARD_PROP_Configuration()
        {
            Property(e => e.CONNECTORAWARDPROPID)
                .HasPrecision(38, 0);

            Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.CONNECTORAWARDPROPID)
                .HasPrecision(38, 0);

            Property(e => e.CONNECTORKEYID)
                .HasPrecision(38, 0);
        }
    }
}
