using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_ONLINE_TEXT_Configuration : EntityTypeConfiguration<EMS_BROKER_ONLINE_TEXT>
    {
        public EMS_BROKER_ONLINE_TEXT_Configuration()
        {
            Property(e => e.BROKERONLINETEXTID)
                .HasPrecision(38, 0);

            Property(e => e.ONLINETEXTPURPOSEID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            Property(e => e.ONLINETEXT)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
