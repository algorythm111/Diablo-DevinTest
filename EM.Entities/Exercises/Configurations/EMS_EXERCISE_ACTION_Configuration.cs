using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_EXERCISE_ACTION_Configuration : EntityTypeConfiguration<EMS_EXERCISE_ACTION>
    {
        public EMS_EXERCISE_ACTION_Configuration()
        {
            Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            Property(e => e.ACTIONTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);
        }
    }
}
