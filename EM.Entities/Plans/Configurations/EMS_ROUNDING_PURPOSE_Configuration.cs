using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_ROUNDING_PURPOSE_Configuration : EntityTypeConfiguration<EMS_ROUNDING_PURPOSE>
    {
        public EMS_ROUNDING_PURPOSE_Configuration()
        {
            Property(e => e.ROUNDINGPURPOSECODE)
                .HasPrecision(38, 0);

            Property(e => e.ROUNDINGPURPOSE)
                .IsUnicode(false);

            Property(e => e.ROUNDINGCATEGORY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.SORTORDER)
                .HasPrecision(38, 0);
        }
    }
}
