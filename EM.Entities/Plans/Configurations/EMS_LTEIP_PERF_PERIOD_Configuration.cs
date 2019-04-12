using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_LTEIP_PERF_PERIOD_Configuration : EntityTypeConfiguration<EMS_LTEIP_PERF_PERIOD>
    {
        public EMS_LTEIP_PERF_PERIOD_Configuration()
        {
            Property(e => e.LTEIPPERFPERIODID)
                .HasPrecision(38, 0);

            Property(e => e.LTEIPPLANID)
                .HasPrecision(38, 0);

            Property(e => e.PERFPERIODNUMBER)
                .HasPrecision(38, 0);

            Property(e => e.PERIODSTARTYEAR)
                .HasPrecision(38, 0);

            Property(e => e.PERIODENDYEAR)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
