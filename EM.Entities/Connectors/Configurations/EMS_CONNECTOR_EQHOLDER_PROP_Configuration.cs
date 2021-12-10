using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_EQHOLDER_PROP_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_EQHOLDER_PROP>
    {
        public EMS_CONNECTOR_EQHOLDER_PROP_Configuration()
        {
            Property(e => e.CONNECTOREQHOLDERPROPID)
                .HasPrecision(38, 0);

            Property(e => e.CONNECTORKEYID)
                .HasPrecision(38, 0);

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.VALUE)
                .HasMaxLength(200);
        }
    }
}
