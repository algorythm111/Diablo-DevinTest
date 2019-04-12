using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_TRANS_TYPE_Configuration : EntityTypeConfiguration<EMS_BROKER_TRANS_TYPE>
    {
        public EMS_BROKER_TRANS_TYPE_Configuration()
        {
            Property(e => e.BROKERTRANSTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERTRANSACTIONTYPE)
                .IsUnicode(false);

            Property(e => e.BROKERTRANSACTIONTYPECODE)
                .IsUnicode(false);

        }
    }
}
