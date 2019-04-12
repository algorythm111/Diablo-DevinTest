using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_EVENT_TYPE_Configuration : EntityTypeConfiguration<EMS_EVENT_TYPE>
    {
        public EMS_EVENT_TYPE_Configuration()
        {
            Property(e => e.EVENTTYPEID)
                .HasPrecision(38, 0);
            Property(e => e.EVENTNAME)
                .IsUnicode(false);
            Property(e => e.DESCRIPTION)
                .IsUnicode(false);
            Property(e => e.SYSTEM)
                .IsUnicode(false);
        }
    }
}
