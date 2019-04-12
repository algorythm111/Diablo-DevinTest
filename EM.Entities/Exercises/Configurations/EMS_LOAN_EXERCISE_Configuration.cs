using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_LOAN_EXERCISE_Configuration : EntityTypeConfiguration<EMS_LOAN_EXERCISE>
    {
        public EMS_LOAN_EXERCISE_Configuration()
        {
            Property(e => e.LOANID)
                .HasPrecision(38, 0);

            Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
