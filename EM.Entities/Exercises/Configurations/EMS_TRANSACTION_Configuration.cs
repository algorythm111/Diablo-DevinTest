using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_TRANSACTION_Configuration : EntityTypeConfiguration<EMS_TRANSACTION>
    {
        public EMS_TRANSACTION_Configuration()
        {
            
                Property(e => e.EMSTRANSACTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.EMSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.NUMBEROFSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.FMVATTRANSACTION)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXABLEGAIN)
                .HasPrecision(38, 0);

            
                Property(e => e.SETTLEMENTPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESWITHHELDFORTAXES)
                .HasPrecision(38, 0);

            
                Property(e => e.CASHTAKEN)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESTAKEN)
                .HasPrecision(38, 0);

            
                Property(e => e.PERFORMANCEFACTOR)
                .HasPrecision(38, 0);

            
                Property(e => e.CASHSPLITPCT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
