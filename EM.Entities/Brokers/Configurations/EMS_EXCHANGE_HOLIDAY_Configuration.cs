using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_EXCHANGE_HOLIDAY_Configuration : EntityTypeConfiguration<EMS_EXCHANGE_HOLIDAY>
    {
        public EMS_EXCHANGE_HOLIDAY_Configuration()
        {
            Property(e => e.EXCHANGEID)
                .IsUnicode(false);

            Property(e => e.HOLIDAYNAME)
                .IsUnicode(false);

            Property(e => e.HOLIDAYTYPE)
                .IsUnicode(false);
        }
    }
}
