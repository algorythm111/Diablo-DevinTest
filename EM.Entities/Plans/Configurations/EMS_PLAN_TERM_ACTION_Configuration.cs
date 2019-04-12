using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PLAN_TERM_ACTION_Configuration : EntityTypeConfiguration<EMS_PLAN_TERM_ACTION>
    {
        public EMS_PLAN_TERM_ACTION_Configuration()
        {
            Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            Property(e => e.EMSAWARDTYPECODE)
                .IsUnicode(false);

            Property(e => e.TERMINATIONTYPELOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.TERMINATIONACTION)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
