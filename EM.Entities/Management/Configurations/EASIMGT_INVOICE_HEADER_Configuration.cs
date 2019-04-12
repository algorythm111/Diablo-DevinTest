using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_INVOICE_HEADER_Configuration : EntityTypeConfiguration<EASIMGT_INVOICE_HEADER>
    {
        public EASIMGT_INVOICE_HEADER_Configuration()
        {
            Property(e => e.INVOICEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.INVOICENUMBER)
                .IsUnicode(false);

            Property(e => e.INVOICETYPE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
