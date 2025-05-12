using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class BS__EMS_STOCK_OPTION_PLAN_Configuration : EntityTypeConfiguration<BS__EMS_STOCK_OPTION_PLAN>
    {
        public BS__EMS_STOCK_OPTION_PLAN_Configuration()
        {

            Property(e => e.STOCKOPTIONPLANID)
            .HasPrecision(38, 0);


            Property(e => e.SECURITYID)
            .HasPrecision(38, 0);


            Property(e => e.STOCKOPTIONPLANNAME)
            .IsUnicode(false);


            Property(e => e.PRICINGMODEL)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.EXPIRATIONYEARS)
            .HasPrecision(8, 3);


            Property(e => e.LASTMODROLEID)
            .HasPrecision(38, 0);


            Property(e => e.LASTMODCOMPANYFIRMID)
            .HasPrecision(38, 0);


            Property(e => e.LASTMODEMPSALESREPID)
            .HasPrecision(38, 0);


            Property(e => e.NEXTGRANTNBRLOCATION)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.GRANTNBRPREFIXLOCATION)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.GRANTNBRSUFFIXLOCATION)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.GRANTNBRPREFIX)
            .IsUnicode(false);


            Property(e => e.GRANTNBRSUFFIX)
            .IsUnicode(false);


            Property(e => e.USEDIVIDENDINPRICING)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ALLOWTAXWHSHARES)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.SEQUENCENUM)
            .HasPrecision(38, 0);


            Property(e => e.EXPENSEALLOCATIONMETHOD)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.COMPUTEVOLATILITYDYNAMICALLY)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.DYNAMICVOLATILITYYEARS)
            .HasPrecision(38, 0);


            Property(e => e.CLIENTOPTIONPLANID)
            .IsUnicode(false);


            Property(e => e.LIMITSAMEDAYSALE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PREADOPTIONEXPALLOCMETHOD)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.GRANTLIFEMODEL)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.FVASOFGRANTORVESTSTARTDATE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.RELEASETERM_TYPE)
            .IsUnicode(false);


            Property(e => e.RELEASETERM_YEARS)
            .HasPrecision(38, 0);


            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);


            Property(e => e.ACCELERATEVESTINGATRETIREMENT)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.SHAREHOLDERAPPROVED)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.FMVGRANTDATEMETHOD)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.VESTROUNDING)
            .IsUnicode(false);


            Property(e => e.OPTUSESALEPRICESELLALLFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.OPTUSESALEPRICESTCFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.RSUSESALEPRICESELLALLFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.RSUSESALEPRICESTCFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ACCELERATEVESTOVERRIDE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ACCELERATEVESTADDITIONALYEARS)
            .HasPrecision(38, 0);


            Property(e => e.GRANTACTIONSETUPCODE)
            .HasPrecision(38, 0);


            Property(e => e.STRAIGHTLINEMETHOD)
            .IsUnicode(false);


            Property(e => e.PARTICIPATEINEARNINGS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.CALCSHARESGRANTEDFROMSALARY)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.RSPORTALSELECTTAXELECTIONMSG)
            .IsUnicode(false);


            Property(e => e.RSPORTALCURRENTTAXELECTIONMSG)
            .IsUnicode(false);


            Property(e => e.RSPORTALSUBMITTAXELECTIONMSG)
            .IsUnicode(false);


            Property(e => e.WHENTOAPPLYDEFAULTTAXMETHOD)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.EXPENSINGSTARTDATEFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.EXERCISEPACKAGECODEID)
            .HasPrecision(38, 0);


            Property(e => e.SHAREPRECISION)
            .HasPrecision(38, 0);


            Property(e => e.PIUVESTINGTYPE)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PIUDISTRIBUTIONMETHOD)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PIUWITHHOLDDISTATPAYOUT)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PIUREQ100PCTVESTING)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PIUCASHDISTACCOUNTINGTYPE)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PIUCASHDISTACCOUNTINGMETHOD)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PIUSTOCKDISTACCOUNTINGTYPE)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PIUSTOCKDISTACCOUNTINGMETHOD)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PIUINCLUDEREPURCHASEDSHARES)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ENABLEPIU)
                .IsFixedLength()
                .IsUnicode(false);

            HasMany(e => e.BS__EMS_OPTION_GRANT)
            .WithOptional(e => e.BS__EMS_STOCK_OPTION_PLAN)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_TRANCHE_ACCELERATION)
            .WithOptional(e => e.BS__EMS_STOCK_OPTION_PLAN)
            .HasForeignKey(e => e.PLANID)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_PLAN_RESERVE_FACTOR)
            .WithOptional(e => e.BS__EMS_STOCK_OPTION_PLAN)
            .WillCascadeOnDelete();

            HasMany(e => e.EMS_RS_SHARE_DISTRIBUTIONS)
               .WithRequired(e => e.BS__EMS_STOCK_OPTION_PLAN)
               .HasForeignKey(e => e.StockOptionPlanId)
               .WillCascadeOnDelete(true);

            HasMany(e => e.EMS_PLAN_RS_SHARE_TAX_ITEMS)
               .WithRequired(e => e.BS__EMS_STOCK_OPTION_PLAN)
               .HasForeignKey(e => e.StockOptionPlanId)
               .WillCascadeOnDelete(true);
        }
    }
}
