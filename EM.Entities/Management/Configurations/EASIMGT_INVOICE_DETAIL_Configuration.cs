using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_INVOICE_DETAIL_Configuration : EntityTypeConfiguration<EASIMGT_INVOICE_DETAIL>
    {
        public EASIMGT_INVOICE_DETAIL_Configuration()
        {
            
                Property(e => e.INVOICEDETAILID)
                .HasPrecision(38, 0);

            
                Property(e => e.INVOICEID)
                .HasPrecision(38, 0);

            
                Property(e => e.PRODUCTITEMID)
                .HasPrecision(38, 0);

            
                Property(e => e.PRODUCTAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.BILLEDAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.PARTICIPANTTIER)
                .HasPrecision(38, 0);

            
                Property(e => e.NOTE)
                .IsUnicode(false);

            
                Property(e => e.BILLINGCYCLEMONTHS)
                .HasPrecision(38, 0);

            
                Property(e => e.INITIALPRICINGTERM)
                .HasPrecision(38, 0);

            
                Property(e => e.INITIALANNUALINCREASECAP)
                .HasPrecision(38, 0);

            
                Property(e => e.SUBSEQANNUALINCREASECAP)
                .HasPrecision(38, 0);

            
                Property(e => e.INACTIVEPARTCOUNTALLOWANCE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
