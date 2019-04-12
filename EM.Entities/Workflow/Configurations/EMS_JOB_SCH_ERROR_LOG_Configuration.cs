using System.Data.Entity.ModelConfiguration;
using EM.Entities.Reports;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_SCH_ERROR_LOG_Configuration : EntityTypeConfiguration<EMS_JOB_SCH_ERROR_LOG>
    {
        public EMS_JOB_SCH_ERROR_LOG_Configuration()
        {
            Property(e => e.ERRORLOGID)
                .HasPrecision(38, 0);

            Property(e => e.EVENTSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.USERSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.ERRORMSG)
                .IsUnicode(false);

            Property(e => e.ERRORCODE)
                .IsUnicode(false);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.EMAILNOTIFICATION)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
