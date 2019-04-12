using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_BATCH_REPORT_PARAM_Configuration : EntityTypeConfiguration<EMS_REPORT_BATCH_REPORT_PARAM>
    {
        public EMS_REPORT_BATCH_REPORT_PARAM_Configuration()
        {
            Property(e => e.REPORTBATCHENTRYID)
                .HasPrecision(38, 0);

            Property(e => e.PARAMCODE)
                .IsUnicode(false);

            Property(e => e.PARAMVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.REPORTBATCHPARAMID)
                .HasPrecision(38, 0);
        }
    }
}
