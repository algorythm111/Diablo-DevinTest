using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PLAN_FMV_DEFINITION_TYPE_Configuration : EntityTypeConfiguration<EMS_PLAN_FMV_DEFINITION_TYPE>
    {
        public EMS_PLAN_FMV_DEFINITION_TYPE_Configuration()
        {
            Property(e => e.FMVTYPE)
                .IsUnicode(false);

            Property(e => e.FMVDESCRIPTION)
                .IsUnicode(false);

            Property(e => e.CATEGORY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.SORTORDER)
                .HasPrecision(38, 0);
        }
    }
}
