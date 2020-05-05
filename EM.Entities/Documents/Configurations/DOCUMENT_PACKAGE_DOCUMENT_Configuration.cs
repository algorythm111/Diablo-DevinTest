using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PACKAGE_DOCUMENT_Configuration : EntityTypeConfiguration<DOCUMENT_PACKAGE_DOCUMENT>
    {
        public DOCUMENT_PACKAGE_DOCUMENT_Configuration()
        {
            ToTable("DOCUMENT_PACKAGE_DOCUMENT");
            HasKey(x => new { x.DOCUMENTPACKAGEID, x.DOCID });
            HasRequired(x => x.DOCUMENT_PACKAGE).WithMany(x => x.DOCUMENT_PACKAGE_DOCUMENTS);
            HasRequired(x => x.EMS_PARTICIPANT_DOCUMENT).WithMany();
            Property(e => e.DOCID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID).HasPrecision(38, 0);
            Property(e => e.ORDINAL).HasPrecision(38, 0);
        }
    }
}
