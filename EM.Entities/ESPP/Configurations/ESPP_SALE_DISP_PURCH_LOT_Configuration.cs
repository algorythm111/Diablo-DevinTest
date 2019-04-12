using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_SALE_DISP_PURCH_LOT_Configuration : EntityTypeConfiguration<ESPP_SALE_DISP_PURCH_LOT>
    {
        public ESPP_SALE_DISP_PURCH_LOT_Configuration()
        {
            
                Property(e => e.PURCHASELOTID)
                .HasPrecision(38, 0);

            
                Property(e => e.DISPOSITIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.EMPLOYEETRANSACTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.NRSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.QD_DDFLAG)
                .IsUnicode(false);

            
                Property(e => e.TAXPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.ORDINARYINCOME)
                .HasPrecision(38, 0);

            
                Property(e => e.CAPITALGAINS)
                .HasPrecision(38, 0);
        }
    }
}
