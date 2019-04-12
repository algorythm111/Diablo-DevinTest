using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_FEE_Configuration : EntityTypeConfiguration<EMS_BROKER_FEE>
    {
        public EMS_BROKER_FEE_Configuration()
        {
            Property(e => e.BROKERFEEID)
                .HasPrecision(38, 0);

            Property(e => e.FEEDESCRIPTION)
                .IsUnicode(false);

            HasMany(e => e.EMS_COMPANY_BROKER_FEE)
                .WithOptional(e => e.EMS_BROKER_FEE)
                .WillCascadeOnDelete();
        }
    }
}
