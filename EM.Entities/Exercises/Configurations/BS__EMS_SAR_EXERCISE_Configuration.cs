using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class BS__EMS_SAR_EXERCISE_Configuration : EntityTypeConfiguration<BS__EMS_SAR_EXERCISE>
    {
        public BS__EMS_SAR_EXERCISE_Configuration()
        {
            
                Property(e => e.SAREXERCISEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SARID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESEXERCISED)
                .HasPrecision(38, 0);

            
                Property(e => e.MARKETPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.CASH)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYISSUEID)
                .HasPrecision(38, 0);

            
                Property(e => e.OPTIONEXERCISEID)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.CLIENTSEQUENCENO)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
