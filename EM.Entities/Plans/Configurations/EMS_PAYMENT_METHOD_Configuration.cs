using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PAYMENT_METHOD_Configuration : EntityTypeConfiguration<EMS_PAYMENT_METHOD>
    {
        public EMS_PAYMENT_METHOD_Configuration()
        {
            Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            Property(e => e.ITEM)
                .IsUnicode(false);

            Property(e => e.METHOD)
                .IsUnicode(false);

            Property(e => e.ALLOWEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            HasMany(e => e.EMS_PLAN_PAYMENT_METHOD)
                .WithRequired(e => e.EMS_PAYMENT_METHOD)
                .HasForeignKey(e => new { e.AWARDTYPE, e.ITEM, e.METHOD });
        }
    }
}
