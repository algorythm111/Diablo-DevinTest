using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class CDI_CACHE_TABLE_Configuration : EntityTypeConfiguration<CDI_CACHE_TABLE>
    {
        public CDI_CACHE_TABLE_Configuration()
        {            
                Property(e => e.CACHETABLEID)
                .HasPrecision(38, 0);
            
                Property(e => e.CACHETABLENAME)
                .IsUnicode(false);
        }
    }
}
