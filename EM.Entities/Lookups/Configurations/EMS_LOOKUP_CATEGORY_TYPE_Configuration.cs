using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Lookups.Configurations
{
    public class EMS_LOOKUP_CATEGORY_TYPE_Configuration : EntityTypeConfiguration<EMS_LOOKUP_CATEGORY_TYPE>
    {
        public EMS_LOOKUP_CATEGORY_TYPE_Configuration()
        {
            Property(e => e.LOOKUPCATEGORYID)
                .HasPrecision(38, 0);

            Property(e => e.LOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.TYPE)
                .IsUnicode(false);
        }
    }
}
