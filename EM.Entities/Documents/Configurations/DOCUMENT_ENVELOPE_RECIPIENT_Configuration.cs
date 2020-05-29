using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_RECIPIENT_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE_RECIPIENT>
    {
        public DOCUMENT_ENVELOPE_RECIPIENT_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE_RECIPIENT");
            HasKey(x => x.DOCUMENTENVELOPERECIPIENTID);
            HasRequired(x => x.DOCUMENT_ENVELOPE).WithMany(x => x.DOCUMENT_ENVELOPE_RECIPIENTS).HasForeignKey(x => x.DOCUMENTENVELOPEID);
            HasOptional(x => x.EMS_EQUITYHOLDER).WithMany().HasForeignKey(x => x.EQUITYHOLDERID);
            HasOptional(x => x.COMPANY_CONTACT).WithMany().HasForeignKey(x => x.COMPANYCONTACTID);
            HasOptional(x => x.DOCUMENT_PKG_RCPT_LINK).WithMany(x => x.DOCUMENT_ENVELOPE_RECIPIENTS).HasForeignKey(x => x.DOCUMENTPKGRCPTLINKID);
            HasOptional(x => x.BS__LOOKUP_VALUE_DistributionGroup).WithMany().HasForeignKey(x => x.DISTRIBUTIONGROUPID);
            Property(x => x.COMPANYCONTACTID).HasPrecision(38, 0);
            Property(x => x.DISTRIBUTIONGROUPID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTENVELOPEID).HasPrecision(38, 0);
            Property(x => x.DocumentEnvelopeRecipientStatus).HasColumnName("DOCUMENTENVELOPERCPTSTATUSID");
            Property(x => x.DOCUMENTENVELOPERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPKGRCPTLINKID).HasPrecision(38, 0);
            Property(x => x.DocumentRecipientAuth).HasColumnName("DOCUMENTRECIPIENTAUTHID");
            Property(x => x.DocumentRecipientRole).HasColumnName("DOCUMENTRECIPIENTROLEID");
            Property(x => x.DocumentRecipientType).HasColumnName("DOCUMENTRECIPIENTTYPEID");
            Property(x => x.EMAIL).IsUnicode(false).HasMaxLength(254);
            Property(x => x.EQUITYHOLDERID).HasPrecision(38, 0);
            Property(x => x.EXTERNALID).IsUnicode(false).HasMaxLength(64);
            Property(x => x.FIRSTNAME).IsUnicode(false).HasMaxLength(50);
            Property(x => x.LASTNAME).IsUnicode(false).HasMaxLength(50);
            Property(x => x.ORDINAL).HasPrecision(38, 0);
            Property(x => x.SMSPHONE).IsUnicode(false).HasMaxLength(50);
        }
    }
}
