using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Taxes.Configurations
{
    public class EMS_TAX_ITEM_TRANSACTIONS_Configuration : EntityTypeConfiguration<EMS_TAX_ITEM_TRANSACTIONS>
    {
        public EMS_TAX_ITEM_TRANSACTIONS_Configuration()
        {
            Property(e => e.TAXITEMID)
                .HasPrecision(38, 0);

            Property(e => e.TRANSACTIONTYPECODE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
