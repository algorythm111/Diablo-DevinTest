using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_TRANSACTION_TYPE_Configuration : EntityTypeConfiguration<EMS_TRANSACTION_TYPE>
    {
        public EMS_TRANSACTION_TYPE_Configuration()
        {
            Property(e => e.TRANSACTIONTYPECODE)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.TAXABLEEVENTCODE)
                .IsUnicode(false);

            Property(e => e.MODIFYYTDTOTALCOMP)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
