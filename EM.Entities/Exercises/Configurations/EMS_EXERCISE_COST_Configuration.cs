using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_EXERCISE_COST_Configuration : EntityTypeConfiguration<EMS_EXERCISE_COST>
    {
        public EMS_EXERCISE_COST_Configuration()
        {
            Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            Property(e => e.EXERCISECOSTID)
                .HasPrecision(38, 0);

            Property(e => e.AMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.CHARGEPARTICIPANTFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.BRKSIDEONLYFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.OVERRIDEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.RATEORAMOUNT)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
