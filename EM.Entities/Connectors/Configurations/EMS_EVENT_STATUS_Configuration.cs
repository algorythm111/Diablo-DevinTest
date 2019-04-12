using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_EVENT_STATUS_Configuration : EntityTypeConfiguration<EMS_EVENT_STATUS>
    {
        public EMS_EVENT_STATUS_Configuration()
        {
            Property(e => e.STATUSCODE)
                .IsUnicode(false);
            Property(e => e.EVENTSTATUSID)
                .HasPrecision(38, 0);
            Property(e => e.EVENTTYPEID)
                .HasPrecision(38, 0);
            Property(e => e.DESCRIPTION)
                .IsUnicode(false);
        }
    }
}
