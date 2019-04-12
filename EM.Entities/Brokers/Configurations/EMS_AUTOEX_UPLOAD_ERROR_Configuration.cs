using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_AUTOEX_UPLOAD_ERROR_Configuration : EntityTypeConfiguration<EMS_AUTOEX_UPLOAD_ERROR>
    {
        public EMS_AUTOEX_UPLOAD_ERROR_Configuration()
        {
            
            Property(e => e.ID)
            .HasPrecision(38, 0);

            
                Property(e => e.ROWNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONIDCODE)
                .IsUnicode(false);

            
                Property(e => e.ERRORCODE)
                .HasPrecision(38, 0);

            
                Property(e => e.INVALIDNUMERICFIELDS)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
