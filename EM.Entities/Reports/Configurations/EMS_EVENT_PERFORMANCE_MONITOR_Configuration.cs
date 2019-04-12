using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_EVENT_PERFORMANCE_MONITOR_Configuration : EntityTypeConfiguration<EMS_EVENT_PERFORMANCE_MONITOR>
    {
        public EMS_EVENT_PERFORMANCE_MONITOR_Configuration()
        {
            Property(e => e.SESSIONID)
                .IsUnicode(false);

            Property(e => e.EVENTNAME)
                .IsUnicode(false);

            Property(e => e.OBJECTNAME)
                .IsUnicode(false);

            Property(e => e.CONDITIONS)
                .IsUnicode(false);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.REPORTGUID)
                .IsUnicode(false);

        }
    }
}
