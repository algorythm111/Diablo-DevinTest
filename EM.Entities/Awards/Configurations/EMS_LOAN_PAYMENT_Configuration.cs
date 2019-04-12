using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_LOAN_PAYMENT_Configuration : EntityTypeConfiguration<EMS_LOAN_PAYMENT>
    {
        public EMS_LOAN_PAYMENT_Configuration()
        {
            Property(e => e.LOANPAYMENTID)
                .HasPrecision(38, 0);

            Property(e => e.PAYMENTTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.AWARDLOANID)
                .HasPrecision(38, 0);

            Property(e => e.PAYMENTAMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.APPLYTO)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
