using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_PART_GROUP_Configuration : EntityTypeConfiguration<EMS_BROKER_PART_GROUP>
    {
        public EMS_BROKER_PART_GROUP_Configuration()
        {
            Property(e => e.BROKERPARTICIPANTGROUPID)
                .HasPrecision(38, 0);

            Property(e => e.PARTICIPANTGROUPCODE)
                .IsUnicode(false);

            Property(e => e.PARTICIPANTGROUP)
                .IsUnicode(false);
        }
    }
}
