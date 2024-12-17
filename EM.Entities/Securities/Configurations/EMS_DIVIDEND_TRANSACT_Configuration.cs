using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class EMS_DIVIDEND_TRANSACT_Configuration : EntityTypeConfiguration<EMS_DIVIDEND_TRANSACT>
    {
        public EMS_DIVIDEND_TRANSACT_Configuration()
        {
            
                Property(e => e.DIVIDENDXACTID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESHELD)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.VESTEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CASHPERSHARE)
                .HasPrecision(38, 0);

            
                Property(e => e.STOCKPERSHARE)
                .HasPrecision(38, 0);

            
                Property(e => e.MARKETPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.TOTALSHARESISSUED)
                .HasPrecision(38, 0);

            
                Property(e => e.TOTALCASHPAYMENT)
                .HasPrecision(38, 0);

            
                Property(e => e.TOTALDIVIDENDVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDID)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTED)
                .HasPrecision(38, 0);

            
                Property(e => e.UNVESTED)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTEDVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.UNVESTEDVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXABLECOMP)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVSEQUENCENUMBER)
                .HasPrecision(38, 0);

                Property(e => e.ISINPREVIEW)
                    .IsFixedLength()
                    .IsUnicode(false);


            HasMany(e => e.BS__EMS_SECURITY_ISSUE)
                .WithOptional(e => e.EMS_DIVIDEND_TRANSACT)
                .WillCascadeOnDelete();
        }
    }
}
