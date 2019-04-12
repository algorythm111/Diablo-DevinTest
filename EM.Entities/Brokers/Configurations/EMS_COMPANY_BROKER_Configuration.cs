using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_COMPANY_BROKER_Configuration : EntityTypeConfiguration<EMS_COMPANY_BROKER>
    {
        public EMS_COMPANY_BROKER_Configuration()
        {
            
                Property(e => e.COMPANYBROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SUPPORTFIXSELLALLFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SUPPORTFIXSELLREMAININGFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SUPPORTFIXSELLTOCOVERFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MAXVALUEFIXTRANSACTION)
                .HasPrecision(38, 0);

            
                Property(e => e.DWACREQUESTTIMING)
                .IsUnicode(false);

            
                Property(e => e.DWACELIGIBLEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DWACNUMBER)
                .IsUnicode(false);

            
                Property(e => e.XCOMMISSIONCOSTPERSHARE)
                .HasPrecision(38, 0);

            
                Property(e => e.MINIMUMCOMMISSIONAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.CHGMARGININTERESTSALEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CHGMARGININTERESTNONSALEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.GTCLIMITORDERSUPPORTEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DAYLIMITORDERSUPPORTEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.GTCMONTHSUNTILEXPIRE)
                .HasPrecision(38, 0);

            
                Property(e => e.GTCDAYSUNTILEXPIRE)
                .HasPrecision(38, 0);

            
                Property(e => e.SECFEEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.STCPADDINGSHRAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.MAXFIXSTCSHRAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.MAXIMUMCOMMISSIONAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.COMMISSIONBASIS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MARGININTYEARDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.MARGININTLOANOUTDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.MARGININTERESTBASISGRANTPRICE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MARGININTERESTBASISTAXES)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MARGININTERESTBASISFEES)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.STOPFIXEXPIRELIMITCANCELORDMSG)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.SHAREORDOLLARAMOUNTCODE)
                .IsFixedLength()
                .IsUnicode(false);

            HasMany(e => e.EMS_COMP_BROKER_REL_SETTING)
                .WithOptional(e => e.EMS_COMPANY_BROKER)
                .WillCascadeOnDelete();
        }
    }
}
