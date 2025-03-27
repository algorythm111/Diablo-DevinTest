using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_SERVICE_PERIOD_OVERRIDE_Configuration : EntityTypeConfiguration<EMS_SERVICE_PERIOD_OVERRIDE>
    {
        private const string METRIC_NUMBER = "METRICNUMBER";
        private const string VESTING_DATE = "VESTINGDATE";
        private const string PERF_SCHEDULE_ID = "PERFSCHEDULEID";
        private const string SEGMENT_METRIC_ID = "SEGMENTMETRICID";

        public EMS_SERVICE_PERIOD_OVERRIDE_Configuration()
        {
            Property(e => e.SERVICEPERIODOVERRIDEID)
                .HasPrecision(38, 0);

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.SOURCE_FLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.RECOGNIZEUNAMTEXP)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.MetricNumber)
                .HasColumnName(METRIC_NUMBER);

            Property(e => e.VestingDate)
                .HasColumnName(VESTING_DATE);

            Property(e => e.PerfScheduleId)
                .HasColumnName(PERF_SCHEDULE_ID);

            Property(e => e.SegmentMetricId)
                .HasColumnName(SEGMENT_METRIC_ID);

            HasOptional(e => e.EMS_PERF_SCHEDULE)
                .WithMany()
                .HasForeignKey(v => v.PerfScheduleId)
                .WillCascadeOnDelete(false);

            HasOptional(e => e.EMS_PERF_SEGMENT_METRIC)
                .WithMany()
                .HasForeignKey(v => v.SegmentMetricId)
                .WillCascadeOnDelete(false);
        }
    }
}
