using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_ENVELOPE_RCPT_LINK_Configuration : EntityTypeConfiguration<DOCUMENT_ENVELOPE_RCPT_LINK>
    {
        public DOCUMENT_ENVELOPE_RCPT_LINK_Configuration()
        {
            ToTable("DOCUMENT_ENVELOPE_RCPT_LINK");
            HasKey(x => x.DOCUMENTENVELOPERCPTLINKID);
            HasRequired(x => x.DOCUMENT_ENVELOPE_RECIPIENT)
                .WithMany(x => x.DOCUMENT_ENVELOPE_RCPT_LINKS)
                .HasForeignKey(x => x.DOCUMENTENVELOPERECIPIENTID);
            HasRequired(x => x.DOCUMENT_PACKAGE_RECIPIENT)
                .WithMany()
                .HasForeignKey(x => x.DOCUMENTPACKAGERECIPIENTID);
            Property(x => x.DOCUMENTENVELOPERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.DOCUMENTPACKAGERECIPIENTID).HasPrecision(38, 0);
            Property(x => x.RecipientLinkType).HasColumnName("DOCUMENTRECIPIENTLINKTYPEID");
        }
    }
}
