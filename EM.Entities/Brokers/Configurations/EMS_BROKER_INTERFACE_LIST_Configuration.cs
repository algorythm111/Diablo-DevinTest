using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_INTERFACE_LIST_Configuration : EntityTypeConfiguration<EMS_BROKER_INTERFACE_LIST>
    {
        public EMS_BROKER_INTERFACE_LIST_Configuration()
        {
            Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_AUTOEX_COMPANY_LIST)
                .WithOptional(e => e.EMS_BROKER_INTERFACE_LIST)
                .WillCascadeOnDelete();
        }
    }
}
