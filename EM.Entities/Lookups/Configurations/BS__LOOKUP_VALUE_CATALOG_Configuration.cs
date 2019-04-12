using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Lookups.Configurations
{
    public class BS__LOOKUP_VALUE_CATALOG_Configuration : EntityTypeConfiguration<BS__LOOKUP_VALUE_CATALOG>
    {
        public BS__LOOKUP_VALUE_CATALOG_Configuration()
        {
            
                Property(e => e.LOOKUPCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.VALUE)
                .IsUnicode(false);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
