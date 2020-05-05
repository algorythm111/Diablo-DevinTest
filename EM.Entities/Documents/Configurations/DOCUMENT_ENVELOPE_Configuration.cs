using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE>
    {
        public DOCUMENT_ENVELOPE_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE");
            HasKey(x => x.DOCUMENTENVELOPEID);
            HasRequired(x => x.DOCUMENT_PACKAGE).WithMany(x => x.DOCUMENT_ENVELOPES);
            Property(e => e.DOCUMENTENVELOPEID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(e => e.EXTERNALID).IsUnicode(false).HasMaxLength(64);
        }
    }
}
