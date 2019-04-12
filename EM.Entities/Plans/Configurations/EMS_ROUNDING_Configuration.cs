using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_ROUNDING_Configuration : EntityTypeConfiguration<EMS_ROUNDING>
    {
        public EMS_ROUNDING_Configuration()
        {
            Property(e => e.ROUNDINGPURPOSECODE)
                .HasPrecision(38, 0);

            Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            Property(e => e.RULE)
                .IsUnicode(false);

            Property(e => e.SHPAYRESCODE)
                .IsUnicode(false);
        }
    }
}
