using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_LOAN_Configuration : EntityTypeConfiguration<EMS_LOAN>
    {
        public EMS_LOAN_Configuration()
        {
            
                Property(e => e.LOANID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOANWINDOWID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOANNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.LOANAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.OPTIONSAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXESAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.INTERESTRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.INTERESTPAID)
                .HasPrecision(38, 0);

            
                Property(e => e.TOTALPAID)
                .HasPrecision(38, 0);

            
                Property(e => e.INTERESTTOMATURITY)
                .HasPrecision(38, 0);

            
                Property(e => e.AMOUNTDUEATMATURITY)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
