using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_APP_SERVICE_PRIORITY_OVR_Configuration : EntityTypeConfiguration<EMS_APP_SERVICE_PRIORITY_OVR>
    {
        public EMS_APP_SERVICE_PRIORITY_OVR_Configuration()
        {
            Property(e => e.SERVICENAME)
                .IsUnicode(false);

            Property(e => e.MACHINENAME)
                .IsUnicode(false);

            Property(e => e.JOBTYPE)
                .HasPrecision(38, 0);

            Property(e => e.HIGHPRIORITYROLE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
