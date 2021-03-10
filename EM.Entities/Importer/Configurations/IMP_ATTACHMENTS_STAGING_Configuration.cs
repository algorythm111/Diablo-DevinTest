using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_ATTACHMENTS_STAGING_Configuration : EntityTypeConfiguration<IMP_ATTACHMENTS_STAGING>
    {
        public IMP_ATTACHMENTS_STAGING_Configuration()
        {
            ToTable("IMP_ATTACHMENTS_STAGING");
            HasKey(x => new { x.RUNLOGID, x.ATTACHMENTNUMBER });
            Property(x => x.ATTACHMENTNUMBER).HasPrecision(38, 0);
            Property(x => x.NAME).IsUnicode(false).HasMaxLength(300);
            Property(x => x.RUNLOGID).HasPrecision(38, 0);
        }
    }
}
