using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_BATCH_PARM_Configuration : EntityTypeConfiguration<EMS_REPORT_BATCH_PARM>
    {
        public EMS_REPORT_BATCH_PARM_Configuration()
        {
            Property(e => e.REPORTBATCHSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.PARAMCODE)
                .IsUnicode(false);

            Property(e => e.PARAMVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
