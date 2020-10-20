using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Migrations.Configurations
{
    public class MIG_MIGRATED_DATA_Configuration : EntityTypeConfiguration<MIG_MIGRATED_DATA>
    {
        public MIG_MIGRATED_DATA_Configuration()
        {
            this.HasKey(md => md.MIGMIGRATEDDATAID);
            this.Property(md => md.MIGMIGRATEDDATAID).HasPrecision(38, 0);
            this.Property(md => md.MIGMIGRATIONSCHEDULEID).HasPrecision(38, 0).IsRequired();
            this.Property(md => md.MIGRATIONDATATYPE).HasColumnName("MIGRATIONDATATYPEID").IsRequired();
            this.Property(md => md.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            this.Property(md => md.DOCUMENTPACKAGEDOCUMENTID).HasPrecision(38, 0);
            this.Property(md => md.DOCUMENTENVELOPEID).HasPrecision(38, 0);

            this.HasRequired(md => md.MIG_MIGRATION_SCHEDULE).WithMany(s => s.MIG_MIGRATED_DATAS).HasForeignKey(md => md.MIGMIGRATIONSCHEDULEID);
            this.HasOptional(md => md.DOCUMENT_PACKAGE).WithMany();
            this.HasOptional(md => md.DOCUMENT_PACKAGE_DOCUMENT).WithMany();
            this.HasOptional(md => md.DOCUMENT_ENVELOPE).WithMany();

            this.HasRequired(md => new { md.MIGMIGRATIONSCHEDULEID, md.MIGRATIONDATATYPE, md.DOCUMENTPACKAGEID });
            this.HasRequired(md => new { md.MIGMIGRATIONSCHEDULEID, md.MIGRATIONDATATYPE, md.DOCUMENTPACKAGEDOCUMENTID });
            this.HasRequired(md => new { md.MIGMIGRATIONSCHEDULEID, md.MIGRATIONDATATYPE, md.DOCUMENTENVELOPEID });
        }
    }
}
