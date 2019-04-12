using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_COMPANY_APPROVE_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_COMPANY_APPROVE>
    {
        public EMS_CONNECTOR_COMPANY_APPROVE_Configuration()
        {
            Property(e => e.CONNECTORCOMPANYAPPROVELOGID)
                .HasPrecision(38, 0);
            Property(e => e.BROKERCOMPANYFILEID)
                .HasPrecision(38, 0);
            Property(e => e.APPROVEFLAG)
                .IsFixedLength()
                .IsUnicode(false);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
