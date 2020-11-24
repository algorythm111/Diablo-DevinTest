using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PROP_PLAN_PAYMENT_METHOD_Configuration : EntityTypeConfiguration<EMS_PROP_PLAN_PAYMENT_METHOD>
    {
        public EMS_PROP_PLAN_PAYMENT_METHOD_Configuration()
        {
            Property(e => e.PROPOSEDPLANID)
                .HasPrecision(38, 0);

            Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            Property(e => e.ITEM)
                .IsUnicode(false);

            Property(e => e.METHOD)
                .IsUnicode(false);

            Property(e => e.ALLOWEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
