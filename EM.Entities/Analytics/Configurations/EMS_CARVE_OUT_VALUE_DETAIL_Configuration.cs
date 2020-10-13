using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Analytics.Configurations
{
    public class EMS_CARVE_OUT_VALUE_DETAIL_Configuration : EntityTypeConfiguration<EMS_CARVE_OUT_VALUE_DETAIL>
    {
        public EMS_CARVE_OUT_VALUE_DETAIL_Configuration()
        {
            Property(e => e.CARVEOUTVALUEDETAILID)
                .IsRequired();

            Property(e => e.COMPANYID)
                .IsRequired();

            Property(e => e.CARVEOUTID)
                .IsRequired();

            Property(e => e.STARTVALUE)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(e => e.ENDVALUE)
                .HasPrecision(38, 0)
                .IsOptional();

            Property(e => e.WITHINVALUERANGE)
                .HasPrecision(38, 0)
                .IsRequired();

            HasRequired(x => x.EMS_CARVE_OUT)
                .WithMany()
                .HasForeignKey(c => c.CARVEOUTID);
        }
    }
}
