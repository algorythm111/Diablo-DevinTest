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

            Property(e => e.CREATEDATETIME)
                .IsRequired();

            Property(e => e.LASTMODUSERID)
                .IsOptional();

            Property(e => e.LASTMODDATETIME)
                .IsOptional();
        }
    }
}
