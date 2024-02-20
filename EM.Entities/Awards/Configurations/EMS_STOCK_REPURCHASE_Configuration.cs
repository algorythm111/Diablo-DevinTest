using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_STOCK_REPURCHASE_Configuration : EntityTypeConfiguration<EMS_STOCK_REPURCHASE>
    {
        public EMS_STOCK_REPURCHASE_Configuration()
        {
            Property(e => e.ID)
                .IsRequired()
                .HasPrecision(38, 0);

            Property(e => e.RSAWARDID)
                .IsRequired()
                .HasPrecision(38, 0);

            Property(e => e.ASOFDATE)
                .IsRequired();
            
            Property(e => e.REPURCHASEDATE)
                .IsRequired();

            Property(e => e.SHARESREPURCHASED)
                .HasPrecision(38, 8);

            Property(e => e.LASTMODDATETIME);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.VESTDATE)
                .IsRequired();

            Property(e => e.REPURCHASEPRICE)
                .HasPrecision(38, 0);

        }
    }
}