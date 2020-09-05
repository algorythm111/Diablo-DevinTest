using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class BS__EMS_STOCK_OPTION_EXERCISE_Configuration : EntityTypeConfiguration<BS__EMS_STOCK_OPTION_EXERCISE>
    {
        public BS__EMS_STOCK_OPTION_EXERCISE_Configuration()
        {
            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESEXERCISED)
                .HasPrecision(38, 0);

            
                Property(e => e.SWAPSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.SAMEDAYSALESHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FEDWHTAXRATE)
                .HasPrecision(6, 2);

            
                Property(e => e.CASH)
                .HasPrecision(38, 2);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.FICATAXRATE)
                .HasPrecision(6, 2);

            
                Property(e => e.MEDICARETAXRATE)
                .HasPrecision(6, 2);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.PREOWNEDSHARESSOLD)
                .HasPrecision(38, 0);

            
                Property(e => e.EMPLOYMENTSTATETAXRATE)
                .HasPrecision(6, 2);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.XBROKERFEES)
                .HasPrecision(10, 2);

            
                Property(e => e.EARLYEXERCISE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LOANAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISEPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXWHINPAYROLL)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ADDITIONALEMPSTATETAXRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.TRADEPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESTRADED)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESTRANSFERRED)
                .HasPrecision(38, 0);

            
                Property(e => e.APPROVED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MARKETPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.PREOWNEDSHARESPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.CASHTRANSACTIONFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CERTIFICATEDESTINATIONCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TAXPRICECODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CLIENTSEQUENCENO)
                .IsUnicode(false);

            
                Property(e => e.EXERCISECOMMENT)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSFER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TRANSCODE)
                .IsUnicode(false);

            
                Property(e => e.SALEPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.XCOMMISSION)
                .HasPrecision(38, 0);

            
                Property(e => e.XSECFEE)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXABLECOMP)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISETYPE)
                .IsUnicode(false);

            
                Property(e => e.ISOEXERCISETAXEDASNQSOFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SHAREELECTION)
                .IsUnicode(false);

            
                Property(e => e.GRANTPRICEPAYMENTMETHOD)
                .IsUnicode(false);

            
                Property(e => e.TAXPAYMENTMETHOD)
                .IsUnicode(false);

            
                Property(e => e.STOCKSWAPMETHOD)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TAKE83BELECTION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.XTRANSACTIONFEES)
                .HasPrecision(38, 0);

            
                Property(e => e.CASHFROMACCOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTPRICEROUNDINGRULE)
                .IsUnicode(false);

            
                Property(e => e.TAXPAYMENTROUNDINGRULE)
                .IsUnicode(false);

            
                Property(e => e.RESIDUALHANDLINGCODEUP)
                .IsUnicode(false);

            
                Property(e => e.RESIDUALHANDLINGCODEDOWN)
                .IsUnicode(false);

            
                Property(e => e.SHARESSOLDGRANTPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESSOLDTAX)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESSOLDTOTAL)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESSOLDVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESWHGRANTPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESWHTAX)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESWHTOTAL)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESWHVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESSWAPGRANTPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESSWAPTAX)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESSWAPTOTAL)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESSWAPVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.FMVSHARESWH)
                .HasPrecision(38, 0);

            
                Property(e => e.FMVSHARESSWAPPED)
                .HasPrecision(38, 0);

            
                Property(e => e.FMVSAR)
                .HasPrecision(38, 0);

            
                Property(e => e.SARROUNDINGRULE)
                .IsUnicode(false);

            
                Property(e => e.SARAPPRECIATIONSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.SARVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.NOTAX1099FLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TOTALTAXRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISESEQUENCENO)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXABLECOMPSELLREMAINING)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERDISTRMETHODCASH)
                .IsUnicode(false);

            
                Property(e => e.BROKERDISTRMETHODSHARES)
                .IsUnicode(false);

            
                Property(e => e.DWACNUMBER)
                .IsUnicode(false);

            
                Property(e => e.FIXPARTIALFILLOKFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ALLOWFIXWHENAPPRVREQFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.READYTOSETTLEOPSFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ADVISORID)
                .HasPrecision(38, 0);

            
                Property(e => e.XOTHERFEES)
                .HasPrecision(38, 0);

            
                Property(e => e.XSHIPPINGFEE)
                .HasPrecision(38, 0);

            
                Property(e => e.BYPASSAUTOEXECUTIONFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FIXSAVEERRORMSG)
                .IsUnicode(false);

            
                Property(e => e.RECORDINPUTSOURCE)
                .IsUnicode(false);

            
                Property(e => e.ORDERTYPE)
                .IsUnicode(false);

            
                Property(e => e.LIMITPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.CANCELLATIONREASONID)
                .HasPrecision(38, 0);

            
                Property(e => e.FAACCOUNTNUMBER)
                .IsUnicode(false);

            
                Property(e => e.RECALCULATEWITHENDOFDAYFMV)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.IS10B51TRADE)
                .IsFixedLength()
                .IsUnicode(false);
            
                Property(e => e.PARTIALFILLFIRSTEXERCISEID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.BS__EMS_SAR_EXERCISE)
                .WithOptional(e => e.BS__EMS_STOCK_OPTION_EXERCISE)
                .HasForeignKey(e => e.OPTIONEXERCISEID);

            
                HasMany(e => e.BS__EMS_SECURITY_ISSUE)
                .WithOptional(e => e.BS__EMS_STOCK_OPTION_EXERCISE)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_ISO_DD)
                .WithOptional(e => e.BS__EMS_STOCK_OPTION_EXERCISE)
                .WillCascadeOnDelete();
        }
    }
}
