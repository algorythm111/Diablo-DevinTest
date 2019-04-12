using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_OFFERING_PERIOD_Configuration : EntityTypeConfiguration<ESPP_OFFERING_PERIOD>
    {
        public ESPP_OFFERING_PERIOD_Configuration()
        {
            
                Property(e => e.OFFERINGPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.ESPPPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.FAIRMARKETVALUEATGRANTDATE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.OFFERINGDURATION)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEDURATION)
                .HasPrecision(38, 0);

            
                Property(e => e.DISCOUNTRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.OFFERINGSHARELIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASESHARELIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.SINGLECONTRIBUTIONLIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.TOTALCASHCONTRIBUTIONLIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYLIMITPERPURCHASE)
                .HasPrecision(38, 0);

            
                Property(e => e.USEEASIFORELIGIBILITY)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OFFERINGPERIODNUM)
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

            
                Property(e => e.GRANTPACKAGECODEID)
                .HasPrecision(38, 0);

            
                Property(e => e.WITHDRAWALSALLOWED)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
