using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_APP_SERVICE_REGISTRY_Configuration : EntityTypeConfiguration<EMS_APP_SERVICE_REGISTRY>
    {
        public EMS_APP_SERVICE_REGISTRY_Configuration()
        {
            Property(e => e.SERVICENAME)
                .IsUnicode(false);

            Property(e => e.MACHINENAME)
                .IsUnicode(false);

            Property(e => e.JOBTYPE)
                .HasPrecision(38, 0);

            Property(e => e.ACTIVE_FLAG)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.MONITOR_FLAG)
                .IsUnicode(false);

            Property(e => e.SID)
                .HasPrecision(38, 0);

            Property(e => e.SERIAL_)
                .HasPrecision(38, 0);

            HasOptional(e => e.EMS_APP_SERVICE_PRIORITY_OVR)
                .WithRequired(e => e.EMS_APP_SERVICE_REGISTRY)
                .WillCascadeOnDelete();

            HasMany(e => e.IMP_IMPORTERPARAMETERTABLE)
                .WithRequired(e => e.EMS_APP_SERVICE_REGISTRY)
                .HasForeignKey(e => new { e.SERVICENAME, e.MACHINENAME });


        }
    }
}
