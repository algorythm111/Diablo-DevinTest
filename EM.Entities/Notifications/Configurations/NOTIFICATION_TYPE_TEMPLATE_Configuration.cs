using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_TYPE_TEMPLATE_Configuration : EntityTypeConfiguration<NOTIFICATION_TYPE_TEMPLATE>
    {
        public NOTIFICATION_TYPE_TEMPLATE_Configuration()
        {
            Property(e => e.TYPETEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPEID)
                .HasPrecision(38, 0);

            Property(e => e.TEMPLATEID)
                .HasPrecision(38, 0);
        }
    }
}
