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
            this.Property(s => s.MIGSCHEDULETYPE).HasColumnName("MIGSCHEDULETYPEID").IsRequired();
            this.Property(s => s.MIGSTATUS).HasColumnName("MIGSTATUSID").IsRequired();
            this.Property(s => s.MIGMIGRATIONTYPE).HasColumnName("MIGMIGRATIONTYPEID").IsRequired();

            this.HasRequired(s => s.BS__EMS_COMPANY).WithMany().HasForeignKey(s => s.COMPANYID);
        }
    }
}
