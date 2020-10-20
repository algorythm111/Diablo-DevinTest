using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Migrations.Configurations
{
    public class MIG_MIGRATION_SCHEDULE_Configuration : EntityTypeConfiguration<MIG_MIGRATION_SCHEDULE>
    {
        public MIG_MIGRATION_SCHEDULE_Configuration()
        {
            this.HasKey(s => s.MIGMIGRATIONSCHEDULEID);
            this.Property(s => s.MIGMIGRATIONSCHEDULEID).HasPrecision(38, 0);
            this.Property(s => s.COMPANYID).HasPrecision(38, 0).IsRequired();
            this.Property(s => s.MIGRATIONDATA).IsRequired();
            this.Property(s => s.MIGRATIONSCHEDULETYPE).HasColumnName("MIGRATIONSCHEDULETYPEID").IsRequired();
            this.Property(s => s.MIGRATIONSTATUS).HasColumnName("MIGRATIONSTATUSID").IsRequired();
            this.Property(s => s.MIGRATIONTYPE).HasColumnName("MIGRATIONTYPEID").IsRequired();
        }
    }
}
