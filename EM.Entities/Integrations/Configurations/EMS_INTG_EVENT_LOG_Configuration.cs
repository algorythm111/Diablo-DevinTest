using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_EVENT_LOG_Configuration : EntityTypeConfiguration<EMS_INTG_EVENT_LOG>
    {
        public EMS_INTG_EVENT_LOG_Configuration()
        {
            Property(e => e.EVENTID)
                .HasPrecision(38, 0);
            Property(e => e.INTGID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
