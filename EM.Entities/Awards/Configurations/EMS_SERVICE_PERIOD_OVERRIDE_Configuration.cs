using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_SERVICE_PERIOD_OVERRIDE_Configuration : EntityTypeConfiguration<EMS_SERVICE_PERIOD_OVERRIDE>
    {
        private const string METRIC_NUMBER = "METRICNUMBER";
        private const string VESTING_DATE = "VESTINGDATE";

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

            Property(v => v.METRICNUMBER)
                .HasColumnName(METRIC_NUMBER);

            Property(v => v.VESTINGDATE)
                .HasColumnName(VESTING_DATE);

        }
    }
}
