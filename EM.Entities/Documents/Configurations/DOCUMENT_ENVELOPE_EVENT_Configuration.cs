using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_EVENT_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE_EVENT>
    {
        public DOCUMENT_ENVELOPE_EVENT_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE_EVENT");
            HasKey(x => x.DOCUMENTENVELOPEEVENTID);
            HasOptional(x => x.BS__EMS_ROLE)
                .WithMany()
                .HasForeignKey(x => x.ROLEID);
            HasOptional(x => x.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(x => x.USERID);
            HasRequired(x => x.DOCUMENT_ENVELOPE)
                .WithMany(x => x.DOCUMENT_ENVELOPE_EVENTS)
                .HasForeignKey(x => x.DOCUMENTENVELOPEID);
            HasOptional(x => x.DOCUMENT_ENVELOPE_MESSAGE)
                .WithMany()
                .HasForeignKey(x => x.EnvelopeMessageType);
            HasOptional(x => x.DOCUMENT_ENVELOPE_RECIPIENT)
                .WithMany(x => x.DOCUMENT_ENVELOPE_EVENTS)
                .HasForeignKey(x => x.DOCUMENTENVELOPERECIPIENTID);
            HasOptional(x => x.NOTIFICATION_QUEUE)
                .WithMany()
                .HasForeignKey(x => x.NOTIFICATIONQUEUEID);
            Property(x => x.EnvelopeEventType).HasColumnName("DOCUMENTENVELOPEEVENTTYPEID");
            Property(x => x.DOCUMENTENVELOPEID).HasPrecision(38, 0);
            Property(x => x.EnvelopeMessageType).HasColumnName("DOCUMENTENVELOPEMESSAGEID");
            Property(x => x.DOCUMENTENVELOPERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.NOTIFICATIONQUEUEID).HasPrecision(38, 0);
            Property(x => x.PERFORMEDBY).IsUnicode(false).HasMaxLength(101);
            Property(x => x.ROLEID).HasPrecision(38, 0);
            Property(x => x.USERID).HasPrecision(38, 0);
            Property(x => x.USER_MESSAGE).IsUnicode(false).HasMaxLength(1000);
            Property(x => x.EnvelopeEventStatus).HasColumnName("ENVELOPEEVENTSTATUSID");
        }
    }
}
