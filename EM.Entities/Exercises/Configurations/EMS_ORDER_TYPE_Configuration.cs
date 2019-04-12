using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_ORDER_TYPE_Configuration : EntityTypeConfiguration<EMS_ORDER_TYPE>
    {
        public EMS_ORDER_TYPE_Configuration()
        {
            Property(e => e.ORDERTYPEDESCR)
                .IsUnicode(false);

            HasMany(e => e.EMS_ORDER)
                .WithRequired(e => e.EMS_ORDER_TYPE)
                .WillCascadeOnDelete(false);
        }
    }
}
