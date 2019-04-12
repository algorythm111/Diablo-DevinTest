using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_SCH_EVENT_Configuration : EntityTypeConfiguration<EMS_JOB_SCH_EVENT>
    {
        public EMS_JOB_SCH_EVENT_Configuration()
        {
            
    Property(e => e.EVENTSCHEDULEID)
    .HasPrecision(38, 0);

            
                Property(e => e.NEXTRUNTIMESPECIFIED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTRUNTIMESPECIFIED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.STARTRUNTIMESPECIFIED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FINALRUNTIMESPECIFIED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FREQUENCYTYPE)
                .HasPrecision(38, 0);

            
                Property(e => e.DAYOFMONTH)
                .HasPrecision(38, 0);

            
                Property(e => e.DAYOFQUARTER)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
