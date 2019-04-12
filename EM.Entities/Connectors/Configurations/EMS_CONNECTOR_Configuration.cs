using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_Configuration : EntityTypeConfiguration<EMS_CONNECTOR>
    {
        public EMS_CONNECTOR_Configuration()
        {
            
               Property(e => e.CONNECTORID)
               .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONNECTORTYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONNECTORINTERFACETYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUESRID)
                .HasPrecision(38, 0);

            
                Property(e => e.IMPORTSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPORTSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SUPPORTSIMPLEMENTATION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CONNECTORRELATIONSHIPID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.CDI_CACHE_CONTROL)
                .WithRequired(e => e.EMS_CONNECTOR)
                .WillCascadeOnDelete(false);
        }
    }
}
