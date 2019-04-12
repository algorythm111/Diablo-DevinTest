using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PLAN_FMV_DEFINITION_Configuration : EntityTypeConfiguration<EMS_PLAN_FMV_DEFINITION>
    {
        public EMS_PLAN_FMV_DEFINITION_Configuration()
        {
            Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            Property(e => e.FMVTYPE)
                .IsUnicode(false);

            Property(e => e.FMVBASIS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.FMVDAYRULE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.FMVCLOSEDMARKETRULE)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
