using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_BATCH_AWARD_TYPE_Configuration : EntityTypeConfiguration<EMS_REPORT_BATCH_AWARD_TYPE>
    {
        public EMS_REPORT_BATCH_AWARD_TYPE_Configuration()
        {
            Property(e => e.REPORTBATCHENTRYID)
                .HasPrecision(38, 0);

            Property(e => e.AWARDTYPECODE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
