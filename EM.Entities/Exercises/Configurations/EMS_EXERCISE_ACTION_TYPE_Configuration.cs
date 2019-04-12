using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_EXERCISE_ACTION_TYPE_Configuration : EntityTypeConfiguration<EMS_EXERCISE_ACTION_TYPE>
    {
        public EMS_EXERCISE_ACTION_TYPE_Configuration()
        {
            Property(e => e.ACTIONTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.ACTIONCODE)
                .IsUnicode(false);

            Property(e => e.ACTIONDESCR)
                .IsUnicode(false);
        }
    }
}
