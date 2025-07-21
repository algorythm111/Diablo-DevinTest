using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_AWARD_Configuration : EntityTypeConfiguration<EMS_RS_AWARD>
    {
        private const string FORFEITURE_METHOD = "FORFEITUREMETHOD";

        public EMS_RS_AWARD_Configuration()
        {

            Property(e => e.RSAWARDID)
            .HasPrecision(38, 0);


            Property(e => e.EQUITYHOLDERID)
            .HasPrecision(38, 0);

            Property(e => e.GRANTPRICE)
           .HasPrecision(38, 0);


            Property(e => e.COMPANYID)
            .HasPrecision(38, 0);


            Property(e => e.SHARESORUNITSISSUED)
            .HasPrecision(38, 0);


            Property(e => e.RESTRICTEDSTOCKTYPECODE)
            .IsUnicode(false);


            Property(e => e.PURCHASEPRICE)
            .HasPrecision(38, 0);


            Property(e => e.VARIABLEOPTIONSCHEDID)
            .HasPrecision(38, 0);


            Property(e => e.MARKETPRICEATAWARD)
            .HasPrecision(38, 0);


            Property(e => e.WITHHOLDSHARESFORTAXESFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.VESTINGTEMPLATEID)
            .HasPrecision(38, 0);


            Property(e => e.VESTINGSCHEDULEID)
            .HasPrecision(38, 0);


            Property(e => e.RELEASEATTERMINATIONFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.TAKE83BELECTION)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);


            Property(e => e.STATUS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.AWARDNUMBER)
            .IsUnicode(false);


            Property(e => e.STOCKOPTIONPLANID)
            .HasPrecision(38, 0);


            Property(e => e.CASHTOWARDSFORFEITURES)
            .HasPrecision(38, 0);


            Property(e => e.FORFEITURERATE)
            .HasPrecision(7, 4);


            Property(e => e.AWARDCOMMENT)
            .IsUnicode(false);


            Property(e => e.ACCOUNTINGMETHODCODE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PAYTAXESWITHPROCEEDS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.SELLSHARESUPONVESTING)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.CURRENTTAXELECTION)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.MAXIMUMPOSSIBLEMULTIPLIER)
            .HasPrecision(38, 0);


            Property(e => e.MINIMUMPOSSIBLEMULTIPLIER)
            .HasPrecision(38, 0);


            Property(e => e.ACCELERATEVESTOVERRIDE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ACCELERATEVESTADDITIONALYEARS)
            .HasPrecision(38, 0);


            Property(e => e.CANCELLEDAWARDID)
            .HasPrecision(38, 0);


            Property(e => e.CANCELLEDAWARDTYPE)
            .IsUnicode(false);


            Property(e => e.REGRANTAWARDID)
            .HasPrecision(38, 0);


            Property(e => e.REGRANTAWARDTYPE)
            .IsUnicode(false);


            Property(e => e.CANCELLEDAWARDFV)
            .HasPrecision(38, 0);


            Property(e => e.GRANTPACKAGECODEID)
            .HasPrecision(38, 0);


            Property(e => e.GRANTACTIONSETUPCODE)
            .HasPrecision(38, 0);


            Property(e => e.SPECIALINSTRUCTIONSCODE)
            .HasPrecision(38, 0);


            Property(e => e.GRANTACTIONSTATUSCODE)
            .HasPrecision(38, 0);


            Property(e => e.GRANTACTIONCHANGEUSERID)
            .HasPrecision(38, 0);


            Property(e => e.DIVEQUIV)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PERFAWARDTYPEID)
            .HasPrecision(38, 0);


            Property(e => e.PERFSCHEDULEID)
            .HasPrecision(38, 0);


            Property(e => e.FAIRVALUEATMOD)
            .HasPrecision(38, 0);


            Property(e => e.SHARESOUTSTANDINGATMOD)
            .HasPrecision(38, 0);


            Property(e => e.SUSPENDVESTPROCESS)
            .HasPrecision(38, 0);


            Property(e => e.ORIGINALRSTYPECODE)
            .IsUnicode(false);


            Property(e => e.ORIGINALSHARESAWARDED)
            .HasPrecision(38, 0);


            Property(e => e.ORIGINALMARKETPRICEATAWARD)
            .HasPrecision(38, 0);


            Property(e => e.SHOWPENDINGONPARTICIPANTPORTAL)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PERFTREATMENTTYPEID)
            .HasPrecision(38, 0);


            Property(e => e.GRANTLIFEMODEL)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.POSTADOPTEXPALLOC)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PERCENTTODEFER)
            .HasPrecision(38, 0);


            Property(e => e.ROUNDINGRULETODEFER)
            .IsUnicode(false);


            Property(e => e.EXPENSINGSTARTDATEFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.STRAIGHTLINEMETHOD)
            .IsUnicode(false);


            Property(e => e.PARTICIPATEINEARNINGS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.EXITVESTTRIGGERMULTIPLE)
                .HasPrecision(38, 6);

            Property(e => e.TAXATIONRETIREMENTELIGIBLE)
               .IsRequired()
               .HasMaxLength(1)
               .IsFixedLength()
               .IsUnicode(false);

            Property(e => e.RULEUID)
                .IsOptional();

            Property(e => e.TAXATIONRULEUID)
                .IsOptional();

            Property(v => v.FORFEITUREMETHOD)
                .HasColumnName(FORFEITURE_METHOD)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.DONOTEXPENSE)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            HasMany(e => e.BS__EMS_SECURITY_ISSUE)
                .WithOptional(e => e.EMS_RS_AWARD)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_GRANT_DOCUMENT)
                .WithOptional(e => e.EMS_RS_AWARD)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_RS_FAIR_VALUE_DETAILS)
                .WithRequired(e => e.EMS_RS_AWARD)
                .HasForeignKey(e => e.AWARDID);


            HasMany(e => e.EMS_RS_TAXABLE_EVENT)
                .WithOptional(e => e.EMS_RS_AWARD)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_TRANCHE_ACCELERATION)
                .WithOptional(e => e.EMS_RS_AWARD)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_RS_AWARD_BANKING)
                .WithOptional(e => e.EMS_RS_AWARD)
                .WillCascadeOnDelete();

            HasOptional(e => e.BS__EMS_COMPANY_RULE_RETIREMENTELIGIBILITY)
                .WithMany()
                .HasForeignKey(e => e.RULEUID)
                .WillCascadeOnDelete(false);

            HasOptional(e => e.BS__EMS_COMPANY_RULE_TAXATIONRETIREMENTELIGIBILITY)
                .WithMany()
                .HasForeignKey(e => e.TAXATIONRULEUID)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_GRANT_ATTRIBUTE_RS_AWARDS)
                .WithRequired(r => r.EMS_RS_AWARD)
                .HasForeignKey(k => k.RSAwardId);

            HasMany(e => e.EMS_GRANT_TRANSFERS)
                .WithOptional(r => r.PARENT_AWARD_GRANT)
                .HasForeignKey(k => k.PARENTAWARDID);

            Property(e => e.MOBILITYENABLED)
                .HasMaxLength(1)
                .IsUnicode(false);

            Property(v => v.MERGINGANDACQUISATIONENABLED)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.MOBILITYSETTING)
                .IsOptional();

            HasMany(e => e.EMS_GRANT_MOBILITY_TAXATION)
                .WithOptional(t => t.RsAward)
                .HasForeignKey(t => t.RSAWARDID);
        }
    }
}
