using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_VALIDATION_KEYNAME_Configuration : EntityTypeConfiguration<EMS_BROKER_VALIDATION_KEYNAME>
    {
        public EMS_BROKER_VALIDATION_KEYNAME_Configuration()
        {
            Property(e => e.EXPORTTYPE)
                .IsRequired()
                .HasMaxLength(200);

            Property(e => e.EXPORTKEYNAME)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
