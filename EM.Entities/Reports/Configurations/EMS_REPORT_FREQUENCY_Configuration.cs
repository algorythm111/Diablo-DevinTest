using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_FREQUENCY_Configuration : EntityTypeConfiguration<EMS_REPORT_FREQUENCY>
    {
        public EMS_REPORT_FREQUENCY_Configuration()
        {
            Property(e => e.FREQUENCYID)
                .HasPrecision(38, 0);

            Property(e => e.REPORTCODE)
                .IsUnicode(false);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.LOOKUPID)
                .HasPrecision(38, 0);

        }
    }
}
