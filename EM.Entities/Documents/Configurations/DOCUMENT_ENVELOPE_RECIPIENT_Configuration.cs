using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_RECIPIENT_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE_RECIPIENT>
    {
        public DOCUMENT_ENVELOPE_RECIPIENT_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE_RECIPIENT");
            HasKey(x => x.DOCUMENTENVELOPERECIPIENTID);
            HasRequired(x => x.DOCUMENT_ENVELOPE).WithMany(x => x.DOCUMENT_ENVELOPE_RECIPIENT);
            HasOptional(x => x.EMS_EQUITYHOLDER).WithMany();
            HasOptional(x => x.BS__EMS_CONTACT_INFO).WithMany();
            HasOptional(x => x.BS__LOOKUP_VALUE_DistributionGroup).WithMany().HasForeignKey(x => x.DISTRIBUTIONGROUPID);
            Property(e => e.CONTACTINFOID).HasPrecision(38, 0);
            Property(e => e.DISTRIBUTIONGROUPID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTENVELOPEID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTENVELOPERECIPIENTID).HasPrecision(38, 0);
            Property(e => e.EMAIL).IsUnicode(false).HasMaxLength(254);
            Property(e => e.EQUITYHOLDERID).HasPrecision(38, 0);
            Property(e => e.EXTERNALID).IsUnicode(false).HasMaxLength(64);
            Property(e => e.FIRSTNAME).IsUnicode(false).HasMaxLength(50);
            Property(e => e.LASTNAME).IsUnicode(false).HasMaxLength(50);
            Property(e => e.ORDINAL).HasPrecision(38, 0);
            Property(e => e.SMSPHONE).IsUnicode(false).HasMaxLength(50);
        }
    }
}
