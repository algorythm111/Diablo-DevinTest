using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Lookups.Configurations
{
    public class EMS_APP_VERSION_Configuration : EntityTypeConfiguration<EMS_APP_VERSION>
    {
        public EMS_APP_VERSION_Configuration()
        {
            Property(e => e.RELEASE_VERSION)
                .IsUnicode(false);
            Property(e => e.RECTYPE)
                .IsFixedLength()
                .IsUnicode(false);
            Property(e => e.NOTES)
                .IsUnicode(false);
        }
    }
}
