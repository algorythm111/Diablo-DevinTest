using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_DOCUMENT_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE_DOCUMENT>
    {
        public DOCUMENT_ENVELOPE_DOCUMENT_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE_DOCUMENT");
            HasKey(x => x.DOCUMENTENVELOPEDOCUMENTID);
            HasRequired(x => x.DOCUMENT_ENVELOPE).WithMany(x => x.DOCUMENT_ENVELOPE_DOCUMENTS).HasForeignKey(x => x.DOCUMENTENVELOPEID);
            HasRequired(x => x.EMS_PARTICIPANT_DOCUMENT).WithMany().HasForeignKey(x => x.DOCID);
            HasOptional(x => x.EMS_PARTICIPANT_DOCUMENT_Certificate).WithMany().HasForeignKey(x => x.CERTIFICATEDOCID);
            HasOptional(x => x.EMS_PARTICIPANT_DOCUMENT_Signed).WithMany().HasForeignKey(x => x.SIGNEDDOCID);
            Property(x => x.CERTIFICATEDOCID).HasPrecision(38, 0);
            Property(x => x.DOCID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTENVELOPEDOCUMENTID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTENVELOPEID).HasPrecision(38, 0);
            Property(x => x.EXTERNALID).IsUnicode(false).HasMaxLength(64);
            Property(x => x.DOCUMENTINDEX).HasPrecision(38, 0);
            Property(x => x.SIGNEDDOCID).HasPrecision(38, 0);
        }
    }
}
