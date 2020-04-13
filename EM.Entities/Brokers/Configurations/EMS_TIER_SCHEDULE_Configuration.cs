using System.Data.Entity.ModelConfiguration;


namespace EM.Entities.Brokers.Configurations
{
    public class EMS_TIER_SCHEDULE_Configuration: EntityTypeConfiguration<EMS_TIER_SCHEDULE>
    {
        public EMS_TIER_SCHEDULE_Configuration()
        {
            Property(e => e.TIERSCHEDULEID)
                .HasPrecision(38, 0);


            Property(e => e.TIERLBOUND)
                .HasPrecision(38, 0);


            Property(e => e.COST)
                .HasPrecision(38, 0);


            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

        }
    }
}
