using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class BS__EMS_OPTION_GRANT_Configuration : EntityTypeConfiguration<BS__EMS_OPTION_GRANT>
    {
        public BS__EMS_OPTION_GRANT_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.OPTIONTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTINGSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.VARIABLEOPTIONSCHEDID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESGRANTED)
                .HasPrecision(38, 0);

            
                Property(e => e.PRICINGTERM)
                .HasPrecision(8, 3);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SHARESFORFEITEDX)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESEXPIREDX)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMCAUSEEXPDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMVOLUNTARYEXPDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMINVOLUNTARYEXPDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMDEATHEXPDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMDISABILITYEXPDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMRETIREMENTEXPDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.ALLOWEARLYEXERCISE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.REQUIREEXERCISEAPPROVAL)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.VESTINGYEARS)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTINGTEMPLATEID)
                .HasPrecision(38, 0);

            
                Property(e => e.REPRICEGRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.ACCOUNTINGMETHODCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.REPRICEEXPENSETERMINATION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DISQUALIFIEDISO)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TERMCAUSEEXPMOS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMVOLUNTARYEXPMOS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMINVOLUNTARYEXPMOS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMDEATHEXPMOS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMDISABILITYEXPMOS)
                .HasPrecision(38, 0);

            
                Property(e => e.TERMRETIREMENTEXPMOS)
                .HasPrecision(38, 0);

            
                Property(e => e.RISKFREEINTERESTRATE)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTPRICE)
                .HasPrecision(38, 0);
                       
                Property(e => e.GRANTPRICEINPUT)
                .HasPrecision(38, 0);

                Property(e => e.EXCHANGERATE)
                    .HasPrecision(38, 0);

                Property(e => e.GRANTNUMBER)
                .IsUnicode(false);

            
                Property(e => e.GRANTLIFEMODEL)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FORFEITURERATE)
                .HasPrecision(7, 4);

            
                Property(e => e.MARKETPRICEATAWARD)
                .HasPrecision(38, 0);

            
                Property(e => e.DEFERTOGRANTEXP)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.GRANTCOMMENT)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ISO422ID)
                .HasPrecision(38, 0);

            
                Property(e => e.ISOEXERCISETAXEDASNQSOFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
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

            
                Property(e => e.FAIRVALUEATMOD)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESOUTSTANDINGATMOD)
                .HasPrecision(38, 0);

            
                Property(e => e.ORIGINALOPTIONTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.ORIGINALSHARESGRANTED)
                .HasPrecision(38, 0);

            
                Property(e => e.ORIGINALGRANTPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.SHOWPENDINGONPARTICIPANTPORTAL)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PERFSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.POSTADOPTEXPALLOC)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PERFTREATMENTTYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.TREATASPERFAWARD)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EXPENSINGSTARTDATEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RETURNEXERCISESTOBROKERFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.STRAIGHTLINEMETHOD)
                .IsUnicode(false);

                Property(e => e.RETIREMENTELIGIBLE)
                .IsRequired()
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);
            
                HasMany(e => e.EMS_TRANCHE_ACCELERATION)
                .WithOptional(e => e.BS__EMS_OPTION_GRANT)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_GRANT_DOCUMENT)
                .WithOptional(e => e.BS__EMS_OPTION_GRANT)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_RS_AWARD_BANKING)
                .WithOptional(e => e.BS__EMS_OPTION_GRANT)
                .WillCascadeOnDelete();
        }
    }
}
