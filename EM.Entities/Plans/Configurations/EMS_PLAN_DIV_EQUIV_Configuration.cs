using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PLAN_DIV_EQUIV_Configuration : EntityTypeConfiguration<EMS_PLAN_DIV_EQUIV>
    {
        public EMS_PLAN_DIV_EQUIV_Configuration()
        {
            Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            Property(e => e.RESTRICTEDSTOCKTYPECODE)
                .IsUnicode(false);

            Property(e => e.DIVEQUIV)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.DEVESTINGMETHOD)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
