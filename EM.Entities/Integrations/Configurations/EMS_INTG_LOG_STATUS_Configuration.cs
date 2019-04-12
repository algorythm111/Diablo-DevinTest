using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_LOG_STATUS_Configuration : EntityTypeConfiguration<EMS_INTG_LOG_STATUS>
    {
        public EMS_INTG_LOG_STATUS_Configuration()
        {
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
            HasMany(e => e.EMS_INTG_EVENT_LOG)
                .WithOptional(e => e.EMS_INTG_LOG_STATUS)
                .HasForeignKey(e => e.STATUS);
        }
    }
}
