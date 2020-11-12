using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class BS__EMS_SECURITIES_Configuration : EntityTypeConfiguration<BS__EMS_SECURITIES>
    {
        public BS__EMS_SECURITIES_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYNAME)
                .IsUnicode(false);

            
                Property(e => e.SECURITYTYPELOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.SERIES)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.AUTHORIZEDSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.CONVERSIONRATIO)
                .HasPrecision(38, 0);

            
                Property(e => e.OUTSTANDINGPUBLICSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.PARVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.VOTINGRIGHTS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.INTERESTRATE)
                .HasPrecision(6, 4);

            
                Property(e => e.CERTIFICATEPREFIX)
                .IsUnicode(false);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.NEXTCERTIFICATENUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONVERSIONSECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.ADDITIONALCONVERSIONCOST)
                .HasPrecision(10, 4);

            
                Property(e => e.PRINCIPALSUM)
                .HasPrecision(38, 0);

            
                Property(e => e.DEBTTERMMONTHS)
                .HasPrecision(38, 0);

            
                Property(e => e.SEQUENCENUM)
                .HasPrecision(38, 0);

            
                Property(e => e.ORIGINALPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.CONVERSIONPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.CLIENTSECURITYID)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DEFAULTMARKETPRICECOLUMN)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.XIEXCHANGEID)
                .IsUnicode(false);

            
                Property(e => e.TICKERSYMBOL)
                .IsUnicode(false);

            
                Property(e => e.SENIORITY)
                .HasPrecision(38, 0);

            
                Property(e => e.LIQUIDATIONPREFMULTIPLIER)
                .HasPrecision(38, 0);

            
                Property(e => e.PARTICIPATION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PARTICIPATIONCAPMULTIPLE)
                .HasPrecision(38, 0);

            
                Property(e => e.DIVIDENDSPAIDCONVERTIBLE)
                .IsUnicode(false);

            
                Property(e => e.DIVIDENDSPAIDNONCONVERTIBLE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DIVIDENDCOMPOUNDING)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DIVIDENDCOMPOUNDINGFREQUENCY)
                .IsUnicode(false);

            
                Property(e => e.DIVIDENDYIELD)
                .HasPrecision(38, 0);

            
                Property(e => e.ISDISPGENCERT)
                .IsFixedLength()
                .IsUnicode(false);

            
                HasMany(e => e.BS__EMS_SECURITY_SCHEDULE)
                .WithRequired(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();
            
                HasMany(e => e.BS__EMS_BLACKOUT_PERIOD)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();

            
                HasMany(e => e.BS__EMS_SAR)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();

            
                HasMany(e => e.BS__EMS_SECURITIES1)
                .WithOptional(e => e.BS__EMS_SECURITIES2)
                .HasForeignKey(e => e.CONVERSIONSECURITYID)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_LTEIP_PLAN)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();

            
                HasMany(e => e.BS__EMS_STOCK_OPTION_PLAN)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_PLAN)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_VOLATILITY_RATE)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();

            
                HasMany(e => e.ESPP_PLAN)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();

            
                HasMany(e => e.ESPP_VOLATILITY_RATE)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_COMPANY_EXTENDED)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .HasForeignKey(e => e.PPTPORTALMARKETPRICESECURITYID)
                .WillCascadeOnDelete();


                // TODO !!! Change to Proposed !!!
                HasMany(e => e.EMS_OUTCOME_SCENARIO_LINK)
                .WithOptional(e => e.BS__EMS_SECURITIES)
                .HasForeignKey(x => x.PROPOSEDSECURITYID)
                .WillCascadeOnDelete();

        }
    }
}
