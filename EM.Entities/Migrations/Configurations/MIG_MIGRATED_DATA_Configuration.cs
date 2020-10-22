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
            this.Property(md => md.MIGMIGRATEDDATATYPE).HasColumnName("MIGMIGRATEDDATATYPEID").IsRequired();
            this.Property(md => md.DOCMGMT_DOCUMENTPACKAGEID).HasPrecision(38, 0);
            this.Property(md => md.DOCMGMT_DOC_DOCUMENTPACKAGEID).HasPrecision(38, 0);
            this.Property(md => md.DOCMGMT_DOC_DOCID).HasPrecision(38, 0);
            this.Property(md => md.DOCMGMT_DOCUMENTENVELOPEID).HasPrecision(38, 0);

            this.HasRequired(md => md.MIG_MIGRATION_SCHEDULE).WithMany(s => s.MIG_MIGRATED_DATAS).HasForeignKey(md => md.MIGMIGRATIONSCHEDULEID);
            this.HasOptional(md => md.DOCMGMT_DOCUMENT_PACKAGE).WithMany().HasForeignKey(md => md.DOCMGMT_DOCUMENTPACKAGEID);
            this.HasOptional(md => md.DOCMGMT_DOC_DOC).WithMany().HasForeignKey(md => new { md.DOCMGMT_DOC_DOCUMENTPACKAGEID, md.DOCMGMT_DOC_DOCID });
            this.HasOptional(md => md.DOCMGMT_DOCUMENT_ENVELOPE).WithMany().HasForeignKey(md => md.DOCMGMT_DOCUMENTENVELOPEID);
        }
    }
}
