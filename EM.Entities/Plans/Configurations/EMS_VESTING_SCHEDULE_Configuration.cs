using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_VESTING_SCHEDULE_Configuration : EntityTypeConfiguration<EMS_VESTING_SCHEDULE>
    {
        public EMS_VESTING_SCHEDULE_Configuration()
        {
            Property(e => e.EMSVESTINGSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.VESTINGYEARS)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.EMSAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
