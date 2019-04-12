using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPTION_TERM_ACTION_Configuration : EntityTypeConfiguration<EMS_OPTION_TERM_ACTION>
    {
        public EMS_OPTION_TERM_ACTION_Configuration()
        {
            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.TERMINATIONTYPELOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.TERMINATIONACTION)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
