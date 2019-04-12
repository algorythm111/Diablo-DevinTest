using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class BS__EMS_DIVIDEND_Configuration : EntityTypeConfiguration<BS__EMS_DIVIDEND>
    {
        public BS__EMS_DIVIDEND_Configuration()
        {
            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDPERIOD)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TOTALDIVIDENDAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXDIVIDENDAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.PROFITDIVIDENDAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CASHPERSHARE)
                .HasPrecision(38, 0);

            
                Property(e => e.STOCKPERSHARE)
                .HasPrecision(38, 0);

            
                Property(e => e.MARKETPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.FISCALPERIODID)
                .HasPrecision(38, 0);
        }
    }
}
