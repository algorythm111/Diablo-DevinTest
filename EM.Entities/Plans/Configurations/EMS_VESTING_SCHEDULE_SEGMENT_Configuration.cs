using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_VESTING_SCHEDULE_SEGMENT_Configuration : EntityTypeConfiguration<EMS_VESTING_SCHEDULE_SEGMENT>
    {
        public EMS_VESTING_SCHEDULE_SEGMENT_Configuration()
        {
            
                Property(e => e.EMSVESTINGSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SEGMENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.PERCENTVESTED)
                .HasPrecision(38, 0);

            
                Property(e => e.FREQUENCY)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.NBRUNITS)
                .HasPrecision(38, 0);

            
                Property(e => e.FAIRVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
