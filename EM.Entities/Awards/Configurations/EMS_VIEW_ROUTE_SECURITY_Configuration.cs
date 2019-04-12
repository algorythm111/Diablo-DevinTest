using System.Data.Entity.ModelConfiguration;
using EM.Entities.Users;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_VIEW_ROUTE_SECURITY_Configuration: EntityTypeConfiguration<EMS_VIEW_ROUTE_SECURITY>
    {
        public EMS_VIEW_ROUTE_SECURITY_Configuration()
        {
            Property(e => e.ROUTEID)
                   .HasPrecision(38, 0);

            Property(e => e.ROUTE)
            .IsUnicode(false);

            Property(e => e.VISIBLE)
            .IsUnicode(false);

            Property(e => e.ROUTE)
            .IsUnicode(false);

            Property(e => e.ISREADONLY)
                .IsUnicode(false);
        }
    }
}
