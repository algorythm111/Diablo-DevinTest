using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_RELATIONSHIP_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_RELATIONSHIP>
    {
        public EMS_CONNECTOR_RELATIONSHIP_Configuration()
        {
            Property(e => e.CONNECTORRELATIONSHIPID)
                .HasPrecision(38, 0);
            Property(e => e.CONNECTORRELATIONSHIPCODE)
                .IsUnicode(false);
            Property(e => e.DESCRIPTION)
                .IsUnicode(false);
            Property(e => e.LASTMODUESRID)
                .HasPrecision(38, 0);
            HasMany(e => e.EMS_CONNECTOR)
                .WithRequired(e => e.EMS_CONNECTOR_RELATIONSHIP)
                .WillCascadeOnDelete(false);
        }
    }
}
