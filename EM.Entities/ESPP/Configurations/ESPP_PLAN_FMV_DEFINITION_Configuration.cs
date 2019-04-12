using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_PLAN_FMV_DEFINITION_Configuration : EntityTypeConfiguration<ESPP_PLAN_FMV_DEFINITION>
    {
        public ESPP_PLAN_FMV_DEFINITION_Configuration()
        {
            Property(e => e.ESPPPLANID)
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
