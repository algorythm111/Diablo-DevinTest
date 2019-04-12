using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class BS__EMS_STK_OPT_PLAN_PROVISION_Configuration : EntityTypeConfiguration<BS__EMS_STK_OPT_PLAN_PROVISION>
    {
        public BS__EMS_STK_OPT_PLAN_PROVISION_Configuration()
        {
            
                Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.OPTIONTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.TERMCAUSEEXPDAYS)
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

            
                Property(e => e.ELIGIBILITYDAYS)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPIRATIONYEARS)
                .HasPrecision(8, 3);

            
                Property(e => e.SALARYPERCENTAGE)
                .HasPrecision(8, 2);

            
                Property(e => e.TERM)
                .HasPrecision(8, 3);

            
                Property(e => e.PRICINGTERMLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.PRICINGTERM)
                .HasPrecision(8, 3);

            
                Property(e => e.REQUIREEXERCISEAPPROVAL)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ALLOWEARLYEXERCISE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTNBRPREFIX)
                .IsUnicode(false);

            
                Property(e => e.GRANTNBRSUFFIX)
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

            
                Property(e => e.DEFERTOGRANTEXP)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPIRATIONMONTHS)
                .HasPrecision(38, 0);

            
                Property(e => e.EXPIRATIONDAYS)
                .HasPrecision(38, 0);
        }
    }
}
