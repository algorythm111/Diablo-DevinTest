using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_EXP_OVR_Configuration : EntityTypeConfiguration<EMS_RS_EXP_OVR>
    {
        public EMS_RS_EXP_OVR_Configuration()
        {
            Property(e => e.RSAWARDID)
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
