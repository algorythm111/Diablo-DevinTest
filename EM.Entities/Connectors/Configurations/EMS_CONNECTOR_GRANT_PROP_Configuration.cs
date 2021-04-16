using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_GRANT_PROP_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_GRANT_PROP>
    {
        public EMS_CONNECTOR_GRANT_PROP_Configuration()
        {
            Property(e => e.CONNECTORGRANTPROPID)
                .HasPrecision(38, 0);

            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.CONNECTORKEYID)
                .HasPrecision(38, 0);
        }
    }
}
