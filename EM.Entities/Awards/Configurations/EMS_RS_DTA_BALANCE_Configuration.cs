using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_DTA_BALANCE_Configuration : EntityTypeConfiguration<EMS_RS_DTA_BALANCE>
    {
        public EMS_RS_DTA_BALANCE_Configuration()
        {
            Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.FASDTABALANCE)
                .HasPrecision(38, 0);

            Property(e => e.SUPPLEMENTALEXPENSE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
