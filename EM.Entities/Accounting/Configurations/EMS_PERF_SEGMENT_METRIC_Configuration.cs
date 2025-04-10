using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_PERF_SEGMENT_METRIC_Configuration : EntityTypeConfiguration<EMS_PERF_SEGMENT_METRIC>
    {
        public EMS_PERF_SEGMENT_METRIC_Configuration ()
        {            

                Property(e => e.SEGMENTMETRICID)
                .HasPrecision(38, 0);


                    Property(e => e.PERFSCHEDULEID)
                    .HasPrecision(38, 0);


                    Property(e => e.UNIQUECYCLEID)
                    .HasPrecision(38, 0);


                    Property(e => e.UNIQUEMETRICID)
                    .HasPrecision(38, 0);


                    Property(e => e.METRICNAME)
                    .IsUnicode(false);


                    Property(e => e.PERCENTOFSHARESGRANTED);


                    Property(e => e.MINPERFFACTOR)
                    .HasPrecision(38, 0);


                    Property(e => e.MAXPERFFACTOR)
                    .HasPrecision(38, 0);


                    Property(e => e.ACTUALPERFFACTOR)
                    .HasPrecision(38, 0);


                    Property(e => e.TIMEQUANTITY)
                    .HasPrecision(38, 0);


                    Property(e => e.TIMEUNIT)
                    .IsFixedLength()
                    .IsUnicode(false);


                    Property(e => e.PERCENTOFCYCLESHARES)
                    .HasPrecision(38, 0);


                    Property(e => e.LASTMODUSERID)
                    .HasPrecision(38, 0);


                    HasMany(e => e.EMS_RS_AWARD_BANKING)
                    .WithRequired(e => e.EMS_PERF_SEGMENT_METRIC)
                    .WillCascadeOnDelete(false);

                    HasMany(e => e.EMS_SERVICE_PERIOD_OVERRIDES)
                    .WithOptional(r => r.EMS_PERF_SEGMENT_METRIC)
                    .HasForeignKey(k => k.SegmentMetricId);

                    HasMany(e => e.EMS_FORFEITURE_EXP_PERCENTAGES)
                    .WithOptional(r => r.EMS_PERF_SEGMENT_METRIC)
                    .HasForeignKey(k => k.SegmentMetricId);

                    HasMany(e => e.EMS_RS_FAIR_VALUE_DETAILS)
                    .WithOptional(r => r.EMS_PERF_SEGMENT_METRIC)
                    .HasForeignKey(k => k.SegmentMetricId);
        }
    }
}