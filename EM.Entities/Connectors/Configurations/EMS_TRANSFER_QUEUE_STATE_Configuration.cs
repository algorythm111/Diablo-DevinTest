using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_TRANSFER_QUEUE_STATE_Configuration : EntityTypeConfiguration<EMS_TRANSFER_QUEUE_STATE>
    {
        public EMS_TRANSFER_QUEUE_STATE_Configuration()
        {            
                Property(e => e.QUEUESTATEID)
                .HasPrecision(38, 0);
            
                Property(e => e.QUEUESTATECODE)
                .IsUnicode(false);
            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);            
        }
    }
}
