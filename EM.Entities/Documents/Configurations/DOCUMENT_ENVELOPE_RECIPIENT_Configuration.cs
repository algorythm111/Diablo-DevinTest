using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_RECIPIENT_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE_RECIPIENT>
    {
        public DOCUMENT_ENVELOPE_RECIPIENT_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE_RECIPIENT");
            HasKey(x => x.DOCUMENTENVELOPERECIPIENTID);
            HasRequired(x => x.DOCUMENT_ENVELOPE)
                .WithMany(x => x.DOCUMENT_ENVELOPE_RECIPIENTS)
                .HasForeignKey(x => x.DOCUMENTENVELOPEID);
            Property(x => x.DOCUMENTENVELOPEID).HasPrecision(38, 0);
            Property(x => x.RecipientStatus).HasColumnName("DOCUMENTENVELOPERCPTSTATUSID");
            Property(x => x.DOCUMENTENVELOPERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.RecipientAuth).HasColumnName("DOCUMENTRECIPIENTAUTHID");
            Property(x => x.RecipientRole).HasColumnName("DOCUMENTRECIPIENTROLEID");
            Property(x => x.RecipientType).HasColumnName("DOCUMENTRECIPIENTTYPEID");
            Property(x => x.EMAIL).IsUnicode(false).HasMaxLength(254);
            Property(x => x.EXTERNALID).IsUnicode(false).HasMaxLength(64);
            Property(x => x.FIRSTNAME).IsUnicode(false).HasMaxLength(50);
            Property(x => x.LASTNAME).IsUnicode(false).HasMaxLength(50);
            Property(x => x.RECIPIENTINDEX).HasPrecision(38, 0);
            Property(x => x.SIGNORDER).HasPrecision(38, 0);
            Property(x => x.SMSPHONE).IsUnicode(false).HasMaxLength(50);
            Property(x => x.VENDORURL).IsUnicode(false).HasMaxLength(1000);
        }
    }
}
