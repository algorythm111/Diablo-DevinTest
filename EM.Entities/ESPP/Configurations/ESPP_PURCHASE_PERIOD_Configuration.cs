using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_PURCHASE_PERIOD_Configuration : EntityTypeConfiguration<ESPP_PURCHASE_PERIOD>
    {
        public ESPP_PURCHASE_PERIOD_Configuration()
        {
            
               Property(e => e.PURCHASEPERIODID)
               .HasPrecision(38, 0);

            
                Property(e => e.OFFERINGPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEPERIODNUM)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASESHARELIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYSHARELIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.FAIRMARKETVALUEATGRANTDATE)
                .HasPrecision(38, 0);

            
                Property(e => e.FMVONBEGINDATE)
                .HasPrecision(38, 0);

            
                Property(e => e.FVO)
                .HasPrecision(38, 0);

            
                HasMany(e => e.ESPP_EMPLOYEE_TRANSACTION)
                .WithOptional(e => e.ESPP_PURCHASE_PERIOD)
                .WillCascadeOnDelete();

            
                HasMany(e => e.ESPP_ENROLLMENT_PERIOD)
                .WithOptional(e => e.ESPP_PURCHASE_PERIOD)
                .WillCascadeOnDelete();
        }
    }
}
