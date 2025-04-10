using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_FAIR_VALUE_DETAILS_Configuration : EntityTypeConfiguration<EMS_RS_FAIR_VALUE_DETAILS>
    {
        private const string PERF_SCHEDULE_ID = "PERFSCHEDULEID";
        private const string SEGMENT_METRIC_ID = "SEGMENTMETRICID";
        public EMS_RS_FAIR_VALUE_DETAILS_Configuration()
        {
            Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            Property(e => e.FAIRMARKETVALUE)
                .IsUnicode(false);

            Property(e => e.PURCHASEPRICE)
                .IsUnicode(false);

            Property(e => e.FAIRVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.RSFVID)
                .HasPrecision(38, 0);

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
