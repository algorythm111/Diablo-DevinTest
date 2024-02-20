using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_PLAN_Configuration : EntityTypeConfiguration<ESPP_PLAN>
    {
        public ESPP_PLAN_Configuration()
        {
            
                Property(e => e.ESPPPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.ESPPPLANNAME)
                .IsUnicode(false);

            
                Property(e => e.ESPPPLANNUM)
                .HasPrecision(38, 0);

                Property(e => e.OFFERINGDURATION)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEDURATION)
                .HasPrecision(38, 0);

            
                Property(e => e.PRICEBASISCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DISCOUNTRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.OFFERINGSHARELIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASESHARELIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.TOTALCASHCONTRIBUTIONLIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.SINGLECONTRIBUTIONLIMIT)
                .HasPrecision(38, 0);

                Property(e => e.ANNUALSHARESLIMIT)
                    .HasPrecision(38, 0);
                       
                Property(e => e.ANNUALCASHCONTRIBUTIONLIMIT)
                    .HasPrecision(38, 0);

                Property(e => e.COMPANYLIMITPERPURCHASE)
                    .HasPrecision(38, 0);

            
                Property(e => e.QUALIFIED423PLAN)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.BLACKSCHOLESCALCTYPE)
                .IsUnicode(false);

            
                Property(e => e.REFUNDABLE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LIMITCONTRIBTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.HYPERBOLICFORFEITURERATE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ACCOUNTINGCHOICE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CLIENTESPPPLANID)
                .IsUnicode(false);

            
                Property(e => e.USEEASIFORELIGIBILITY)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.GRANTDATEDEF)
                .HasPrecision(38, 0);

            
                Property(e => e.OVERLIMITREFUND)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FRACTIONREFUND)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.INCLUDEINTEXPENSE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CLIENTPLANIDUBS)
                .IsUnicode(false);

            
                Property(e => e.ROLL_FORWARD_TO_NEW_OFFERING)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CEASE_PARTICIPATE_SEL_GROUP)
                .HasPrecision(38, 0);

            
                Property(e => e.SEL_GROUP1_TEXT)
                .IsUnicode(false);

            
                Property(e => e.SEL_GROUP2_TEXT)
                .IsUnicode(false);

            
                Property(e => e.SEL_GROUP3_SUSPEND_TEXT)
                .IsUnicode(false);

            
                Property(e => e.SEL_GROUP3_WITHDRAW_TEXT)
                .IsUnicode(false);

            
                Property(e => e.ALLOW_PERCENT_CONTRIB)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ALLOW_AMOUNT_CONTRIB)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PERCENT_CONTRIB_MIN)
                .HasPrecision(38, 0);

            
                Property(e => e.PERCENT_CONTRIB_MAX)
                .HasPrecision(38, 0);

            
                Property(e => e.AMOUNT_CONTRIB_MIN)
                .HasPrecision(38, 0);

            
                Property(e => e.AMOUNT_CONTRIB_MAX)
                .HasPrecision(38, 0);

            
                Property(e => e.PAYROLL_DEDUCT_ELEC_TEXT)
                .IsUnicode(false);

            
                Property(e => e.LOCKOUT_PRIOR_TO_PP_DAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.LOCKOUT_PERIOD_TEXT)
                .IsUnicode(false);

            
                Property(e => e.MID_CYCLE_INCREASE_ALLOWED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MID_CYCLE_DECREASE_ALLOWED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.MID_CYCLE_INC_ALLOWED_TIMES)
                .HasPrecision(38, 0);

            
                Property(e => e.MID_CYCLE_DEC_ALLOWED_TIMES)
                .HasPrecision(38, 0);

            
                Property(e => e.TERM_CONTRIB_TREATMENT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.WITHDRAWALSALLOWED)
                .IsFixedLength()
                .IsUnicode(false);


                Property(e => e.RESTRICTTOSINGLEOFFERINGPERIOD)
                .IsFixedLength()
                .IsUnicode(false);

                HasMany(e => e.ESPP_OFFERING_PERIOD)
                .WithOptional(e => e.ESPP_PLAN)
                .WillCascadeOnDelete();


                HasMany(e => e.ESPP_PURCHASE)
                .WithOptional(e => e.ESPP_PLAN)
                .WillCascadeOnDelete();


                HasMany(e => e.ESPP_YR_CONTRIBS)
                .WithOptional(e => e.ESPP_PLAN)
                .WillCascadeOnDelete();

                Property(e => e.PLANCURRENCY)
                .HasMaxLength(3)
                .IsFixedLength()
                .IsUnicode(false);

        }
    }
}
