using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PSU_PLAN_PARAMETERS_Configuration : EntityTypeConfiguration<EMS_PSU_PLAN_PARAMETERS>
    {
        public EMS_PSU_PLAN_PARAMETERS_Configuration()
        {
            Property(e => e.EMSPLANID)
                .HasPrecision(38, 0);

            Property(e => e.PERFORMANCEYEARS)
                .HasPrecision(38, 0);

            Property(e => e.PAYOUTYEARS)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
