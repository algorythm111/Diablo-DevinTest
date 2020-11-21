using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.LongShares.Configurations
{
    public class EMS_LONG_SHARES_TRANSACTION_Configuration : EntityTypeConfiguration<EMS_LONG_SHARES_TRANSACTION>
    {
        public EMS_LONG_SHARES_TRANSACTION_Configuration()
        {
            Property(e => e.TRANSACTIONID)
                .HasPrecision(38, 0);

            Property(e => e.LOTID)
                .HasPrecision(38, 0);

            Property(e => e.ORDERID)
                .HasPrecision(38, 0);

            Property(e => e.SHARESFILLED)
                .HasPrecision(38, 0);

            Property(e => e.SHARESREQUESTED)
                .HasPrecision(38, 0);

            Property(e => e.SALEPRICE)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.DDCHECKED)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            HasOptional(e => e.EMS_ORDER)
                .WithMany()
                .HasForeignKey(e => e.ORDERID)
                .WillCascadeOnDelete(false);
        }
    }
}
