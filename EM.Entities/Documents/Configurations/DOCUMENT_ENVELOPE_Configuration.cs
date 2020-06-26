using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE>
    {
        public DOCUMENT_ENVELOPE_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE");
            HasKey(x => x.DOCUMENTENVELOPEID);
            HasRequired(x => x.DOCUMENT_PACKAGE).WithMany(x => x.DOCUMENT_ENVELOPES).HasForeignKey(x => x.DOCUMENTPACKAGEID);
            HasRequired(x => x.DOCUMENT_PACKAGE_RELEASE).WithMany().HasForeignKey(x => x.DOCUMENTPACKAGERELEASEID);
            Property(x => x.CREATEDBYUSERID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTENVELOPEID).HasPrecision(38, 0);
            Property(x => x.DocumentEnvelopeStatus).HasColumnName("DOCUMENTENVELOPESTATUSID").IsRequired();
            Property(x => x.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(x => x.EXTERNALID).IsUnicode(false).HasMaxLength(64);
            Property(x => x.VOIDEDREASON).HasMaxLength(256);
            Property(x => x.VENDORURL).HasMaxLength(1000);
            Property(x => x.DOCUMENTPACKAGERELEASEID).HasPrecision(38, 0);
        }
    }
}
