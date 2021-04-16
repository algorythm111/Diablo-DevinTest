using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_KEYNAME_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_KEYNAME>
    {
        public EMS_CONNECTOR_KEYNAME_Configuration()
        {
            Property(e => e.CONNECTORKEYNAMEID)
                .HasPrecision(38, 0);

            Property(e => e.KEYNAME)
                .IsUnicode(false);

            Property(e => e.LASTMODIFIEDUSER)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_CONNECTOR_KEY)
                .WithRequired(e => e.EMS_CONNECTOR_KEYNAME)
                .WillCascadeOnDelete(false);
        }
    }
}
