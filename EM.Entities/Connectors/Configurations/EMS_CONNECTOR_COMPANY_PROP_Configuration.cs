using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_COMPANY_PROP_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_COMPANY_PROP>
    {
        public EMS_CONNECTOR_COMPANY_PROP_Configuration()
        {
            Property(e => e.CONNECTORCOMPANYPROPID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.CONNECTORKEYID)
                .HasPrecision(38, 0);
        }
    }
}
