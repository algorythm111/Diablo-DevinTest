using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications.Configurations
{
    public class NOTIFICATION_TRACKING_STATE_Configuration : EntityTypeConfiguration<NOTIFICATION_TRACKING_STATE>
    {
        public NOTIFICATION_TRACKING_STATE_Configuration()
        {
            Property(e => e.TRACKINGSTATEID)
                .HasPrecision(38, 0);

            Property(e => e.TRACKINGSTATECODE)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            HasMany(e => e.NOTIFICATION_QUEUE)
                .WithOptional(e => e.NOTIFICATION_TRACKING_STATE)
                .WillCascadeOnDelete();
        }
    }
}
