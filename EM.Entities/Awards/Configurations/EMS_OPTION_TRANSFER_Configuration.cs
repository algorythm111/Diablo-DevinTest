using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPTION_TRANSFER_Configuration : EntityTypeConfiguration<EMS_OPTION_TRANSFER>
    {
        public EMS_OPTION_TRANSFER_Configuration()
        {
            Property(e => e.TRANSFERID)
                .HasPrecision(38, 0);

            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.SHARESTRANSFERRED)
                .HasPrecision(38, 0);

            Property(e => e.FMVONTRANSACTIONDATE)
                .HasPrecision(38, 0);

            Property(e => e.TRANSFERPRICE)
                .HasPrecision(38, 0);

            Property(e => e.CLIENTSEQUENCENO)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
