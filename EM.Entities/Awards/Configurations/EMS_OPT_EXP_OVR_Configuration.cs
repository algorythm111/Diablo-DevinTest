using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPT_EXP_OVR_Configuration : EntityTypeConfiguration<EMS_OPT_EXP_OVR>
    {
        public EMS_OPT_EXP_OVR_Configuration()
        {
            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.EXPENSETODATE)
                .HasPrecision(38, 0);

            Property(e => e.CEEXPENSETODATE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.VESTEDEXPENSE)
                .HasPrecision(38, 0);
        }
    }
}
