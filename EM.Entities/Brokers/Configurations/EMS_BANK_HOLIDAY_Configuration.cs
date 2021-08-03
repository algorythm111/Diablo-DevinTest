using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BANK_HOLIDAY_Configuration : EntityTypeConfiguration<EMS_BANK_HOLIDAY>
    {
        public EMS_BANK_HOLIDAY_Configuration()
        {
            Property(e => e.BANKHOLIDAYID)
                .IsUnicode(false);

            Property(e => e.HOLIDAYNAME)
                .IsUnicode(false);

            Property(e => e.HOLIDAYTYPE)
                .IsUnicode(false);
        }
    }
}
