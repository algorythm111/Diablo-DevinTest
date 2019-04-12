using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPTION_DTA_BALANCE_Configuration : EntityTypeConfiguration<EMS_OPTION_DTA_BALANCE>
    {
        public EMS_OPTION_DTA_BALANCE_Configuration()
        {
            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.FASDTABALANCE)
                .HasPrecision(38, 0);

            Property(e => e.APBDTABALANCE)
                .HasPrecision(38, 0);

            Property(e => e.SUPPLEMENTALEXPENSE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
