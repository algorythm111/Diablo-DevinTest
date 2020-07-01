using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_MESSAGE_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE_MESSAGE>
    {
        public DOCUMENT_ENVELOPE_MESSAGE_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE_MESSAGE");
            HasKey(x => x.EnvelopeMessageType);
            Property(x => x.DOCUMENTENVELOPEMESSAGECODE).IsUnicode(false).HasMaxLength(32);
            Property(x => x.EnvelopeMessageType).HasColumnName("DOCUMENTENVELOPEMESSAGEID");
            Property(x => x.MESSAGE).IsUnicode(false).HasMaxLength(500);
        }
    }
}
