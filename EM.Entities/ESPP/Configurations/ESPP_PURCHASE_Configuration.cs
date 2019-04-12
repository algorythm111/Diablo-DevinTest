using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_PURCHASE_Configuration : EntityTypeConfiguration<ESPP_PURCHASE>
    {
        public ESPP_PURCHASE_Configuration()
        {
            
                Property(e => e.PURCHASEID)
                .HasPrecision(38, 0);

            
                Property(e => e.ESPPPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.TOTALCASHCONTRIBUTION)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.FMVONPURCHDATE)
                .HasPrecision(38, 0);

            
                Property(e => e.SEQUENCENR)
                .HasPrecision(38, 0);

            
                HasMany(e => e.ESPP_EMPLOYEE_TRANSACTION)
                .WithOptional(e => e.ESPP_PURCHASE)
                .WillCascadeOnDelete();
        }
    }
}
