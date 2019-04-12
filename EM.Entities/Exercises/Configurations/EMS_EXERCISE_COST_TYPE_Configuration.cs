using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_EXERCISE_COST_TYPE_Configuration : EntityTypeConfiguration<EMS_EXERCISE_COST_TYPE>
    {
        public EMS_EXERCISE_COST_TYPE_Configuration()
        {
            Property(e => e.EXERCISECOSTID)
                .HasPrecision(38, 0);

            Property(e => e.EXERCISECOSTCODE)
                .IsUnicode(false);

            Property(e => e.EXERCISECOSTDESCR)
                .IsUnicode(false);

            Property(e => e.PARTONLYFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.BRKONLYFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CUSTOMFEEFLAG)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
