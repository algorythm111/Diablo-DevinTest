using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_DNS_RESERVED_NAME_Configuration : EntityTypeConfiguration<EMS_DNS_RESERVED_NAME>
    {
        public EMS_DNS_RESERVED_NAME_Configuration()
        {
            Property(e => e.NAME)
                .IsUnicode(false);
        }
    }
}
