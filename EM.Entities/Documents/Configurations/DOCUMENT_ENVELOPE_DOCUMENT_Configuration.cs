using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_DOCUMENT_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE_DOCUMENT>
    {
        public DOCUMENT_ENVELOPE_DOCUMENT_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE_DOCUMENT");
            HasKey(x => x.DOCUMENTENVELOPEDOCUMENTID);
            HasRequired(x => x.DOCUMENT_ENVELOPE).WithMany(x => x.DOCUMENT_ENVELOPE_DOCUMENT);
            HasRequired(x => x.EMS_PARTICIPANT_DOCUMENT).WithMany().HasForeignKey(x => x.DOCID);
            HasOptional(x => x.EMS_PARTICIPANT_DOCUMENT_Signed).WithMany().HasForeignKey(x => x.SIGNEDDOCID);
            Property(e => e.DOCID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTENVELOPEDOCUMENTID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTENVELOPEID).HasPrecision(38, 0);
            Property(e => e.EXTERNALID).IsUnicode(false).HasMaxLength(64);
            Property(e => e.ORDINAL).HasPrecision(38, 0);
            Property(e => e.SIGNEDDOCID).HasPrecision(38, 0);
        }
    }
}
