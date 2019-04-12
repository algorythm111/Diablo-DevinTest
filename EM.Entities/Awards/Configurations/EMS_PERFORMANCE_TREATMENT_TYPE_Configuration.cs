using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_PERFORMANCE_TREATMENT_TYPE_Configuration : EntityTypeConfiguration<EMS_PERFORMANCE_TREATMENT_TYPE>
    {
        public EMS_PERFORMANCE_TREATMENT_TYPE_Configuration()
        {
            Property(e => e.PERFTREATMENTTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.PERFTREATMENTTYPEDESC)
                .IsUnicode(false);

            HasMany(e => e.EMS_RS_AWARD)
                .WithRequired(e => e.EMS_PERFORMANCE_TREATMENT_TYPE)
                .WillCascadeOnDelete(false);


        }
    }
}
