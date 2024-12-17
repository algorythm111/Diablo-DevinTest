using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_DIV_EQUIV_PAYMENT_Configuration : EntityTypeConfiguration<EMS_DIV_EQUIV_PAYMENT>
    {
        public EMS_DIV_EQUIV_PAYMENT_Configuration()
        {
            
                Property(e => e.DIVEQUIVPAYMENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.RESTRICTEDSTOCKTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.DIVEQUIV)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FMV)
                .HasPrecision(38, 0);

            
                Property(e => e.SHAREPAYMENTRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.CASHPAYMENTRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.DEVESTINGMETHOD)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.INTERESTRATE)
                    .HasPrecision(38, 0);

                Property(e => e.ISINPREVIEW)
                    .IsFixedLength()
                    .IsUnicode(false);
        }
    }
}
