using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Menus.Configurations
{
    public class EMS_API_ROUTE_SECURITY_Configuration : EntityTypeConfiguration<EMS_API_ROUTE_SECURITY>
    {
        public EMS_API_ROUTE_SECURITY_Configuration()
        {
            Property(e => e.ROUTEID)
                .HasPrecision(38, 0);

            Property(e => e.ROUTE)
                .IsUnicode(false);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.HTTPGET)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.HTTPPOST)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.HTTPPUT)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.HTTPDELETE)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
