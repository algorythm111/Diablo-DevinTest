using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_CACHE_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_CACHE>
    {
        public EMS_CONNECTOR_CACHE_Configuration()
        {            
                Property(e => e.CONNECTORCACHEID)
                .HasPrecision(38, 0);
            
                Property(e => e.PRELOADCACHE)
                .IsUnicode(false);            
        }
    }
}
