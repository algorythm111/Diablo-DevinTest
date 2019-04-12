using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_PERFORMANCE_AWARD_TYPE_Configuration : EntityTypeConfiguration<EMS_PERFORMANCE_AWARD_TYPE>
    {
        public EMS_PERFORMANCE_AWARD_TYPE_Configuration()
        {
            Property(e => e.PERFAWARDTYPEID)
                   .HasPrecision(38, 0);

            Property(e => e.PERFAWARDTYPEDESCR)
                .IsUnicode(false);

            HasMany(e => e.EMS_PERF_SCHEDULE)
                .WithRequired(e => e.EMS_PERFORMANCE_AWARD_TYPE)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_RS_AWARD)
                .WithRequired(e => e.EMS_PERFORMANCE_AWARD_TYPE)
                .WillCascadeOnDelete(false);

        }
    }
}
