using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_UPLOAD_DOCUMENTS_STAGING_Configuration : EntityTypeConfiguration<IMP_UPLOAD_DOCUMENTS_STAGING>
    {
        public IMP_UPLOAD_DOCUMENTS_STAGING_Configuration()
        {
            ToTable("IMP_UPLOAD_DOCUMENTS_STAGING");
            HasKey(x => new { x.RUNLOGID, x.FILERECNUM });
            HasRequired(x => x.IMP_RUNLOG).WithMany().HasForeignKey(x => x.RUNLOGID);
            Property(x => x.CATEGORYCODE).IsUnicode(false).HasMaxLength(50);
            Property(x => x.FILENAME).IsUnicode(false).HasMaxLength(300);
            Property(x => x.FILERECNUM).HasPrecision(38, 0);
            Property(x => x.FRIENDLYNAME).IsUnicode(false).HasMaxLength(200);
            Property(x => x.LINKEDGRANTDATE).IsUnicode(false).HasMaxLength(10);
            Property(x => x.LINKEDGRANTNUMBER).IsUnicode(false).HasMaxLength(100);
            Property(x => x.LINKEDGRANTTYPE).IsUnicode(false).HasMaxLength(25);
            Property(x => x.LINKEDPARTICIPANTID).IsUnicode(false).HasMaxLength(25);
            Property(x => x.LINKTYPE).IsUnicode(false).HasMaxLength(32);
            Property(x => x.RUNLOGID).HasPrecision(38, 0);
            Property(x => x.Status).HasColumnName("STATUS");
        }
    }
}
