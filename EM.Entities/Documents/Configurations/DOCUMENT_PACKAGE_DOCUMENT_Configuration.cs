using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PACKAGE_DOCUMENT_Configuration : EntityTypeConfiguration<DOCUMENT_PACKAGE_DOCUMENT>
    {
        public DOCUMENT_PACKAGE_DOCUMENT_Configuration()
        {
            ToTable("DOCUMENT_PACKAGE_DOCUMENT");
            HasKey(x => new { x.DOCUMENTPACKAGEID, x.DOCID });
            HasRequired(x => x.DOCUMENT_PACKAGE).WithMany(x => x.DOCUMENT_PACKAGE_DOCUMENTS).HasForeignKey(x => x.DOCUMENTPACKAGEID);
            HasRequired(x => x.EMS_PARTICIPANT_DOCUMENT).WithMany().HasForeignKey(x => x.DOCID);
            Property(x => x.DOCID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(x => x.LASTMODUSERID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTINDEX).HasPrecision(38, 0);
            HasIndex(x => new { x.DOCUMENTPACKAGEID, x.DOCUMENTINDEX }).IsUnique();
        }
    }
}
