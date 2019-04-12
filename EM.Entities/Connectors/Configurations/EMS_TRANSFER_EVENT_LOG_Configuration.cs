using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_TRANSFER_EVENT_LOG_Configuration : EntityTypeConfiguration<EMS_TRANSFER_EVENT_LOG>
    {
        public EMS_TRANSFER_EVENT_LOG_Configuration()
        {
            
                Property(e => e.TRANSFEREVENTLOGID)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSFERQUEUEID)
                .HasPrecision(38, 0);

            
                Property(e => e.EVENTTYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.RETRYCOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.EVENTSTATUSID)
                .HasPrecision(38, 0);

            
                Property(e => e.DETAILS)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
