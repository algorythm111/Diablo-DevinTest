using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class EMS_DIVIDEND_Configuration : EntityTypeConfiguration<EMS_DIVIDEND>
    {
        public EMS_DIVIDEND_Configuration()
        {
            
               Property(e => e.DIVIDENDID)
               .HasPrecision(38, 0);

            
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

            
                Property(e => e.DIVIDENDIDENTIFIER)
                .IsUnicode(false);

            
                Property(e => e.DIVIDENDROUNDINGRULE)
                .IsUnicode(false);

            
                Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.RESTRICTEDSTOCKTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.AWARDORSECURITY)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TAXABLECOMPFMV)
                .HasPrecision(38, 0);

                Property(e => e.ISINPREVIEW)
                    .IsFixedLength()
                    .IsUnicode(false);


            HasMany(e => e.EMS_DIVIDEND_TRANSACT)
                .WithOptional(e => e.EMS_DIVIDEND)
                .WillCascadeOnDelete();
        }
    }
}
