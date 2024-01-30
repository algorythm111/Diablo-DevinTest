using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_EMPLOYEE_TRANSACTION_Configuration : EntityTypeConfiguration<ESPP_EMPLOYEE_TRANSACTION>
    {
        public ESPP_EMPLOYEE_TRANSACTION_Configuration()
        {
            
                Property(e => e.EMPLOYEETRANSACTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEID)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONAMOUNTUS)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.EXCHANGERATE)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONAMOUNTFOREIGN)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CLIENTEMPLOYEETRANSACTIONID)
                .IsUnicode(false);

            
                Property(e => e.CONTRIBUTIONTYPE)
                .IsUnicode(false);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.PURCHASESEQNR)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEPRICE)
                .HasPrecision(38, 0);

            
                HasMany(e => e.ESPP_SALE_DISP_PURCH_LOT)
                .WithOptional(e => e.ESPP_EMPLOYEE_TRANSACTION)
                .WillCascadeOnDelete();

            
                HasMany(e => e.ESPP_PAYROLL_ELECTION)
                .WithOptional(e => e.ESPP_EMPLOYEE_TRANSACTION)
                .HasForeignKey(e => e.REFUNDTXNID)
                .WillCascadeOnDelete();

                Property(e => e.CONTRIBUTIONAMOUNTINPUT)
                 .HasPrecision(38, 0);

                Property(e => e.EXCHANGERATE)
                 .HasPrecision(38, 0);

                Property(e => e.CONTRIBUTIONCURRENCY)
                .HasMaxLength(3)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
