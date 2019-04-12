using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_APP_SERVICE_VALIDATION_Configuration : EntityTypeConfiguration<EMS_APP_SERVICE_VALIDATION>
    {
        public EMS_APP_SERVICE_VALIDATION_Configuration()
        {
            Property(e => e.SERVICENAME)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.HEARTBEATINTERVALMINUTES)
                .HasPrecision(38, 0);

            Property(e => e.MONITOR_FLAG)
                .IsUnicode(false);

            Property(e => e.HEARTBEATALERTTHRESHOLDSECONDS)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_APP_SERVICE_REGISTRY)
                .WithRequired(e => e.EMS_APP_SERVICE_VALIDATION)
                .WillCascadeOnDelete(false);
        }
    }
}
