using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_FILE_DEPENDENCY_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_FILE_DEPENDENCY>
    {
        public EMS_CONNECTOR_FILE_DEPENDENCY_Configuration()
        {
            Property(e => e.CONNECTORFILEDEPENDENCYID)
                .HasPrecision(38, 0);
            Property(e => e.PARENTFILEID)
                .HasPrecision(38, 0);
            Property(e => e.DEPENDENTFILEID)
                .HasPrecision(38, 0);
        }
    }
}
