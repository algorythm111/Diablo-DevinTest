using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_OPTION_CANCELLATION_Configuration : EntityTypeConfiguration<EMS_OPTION_CANCELLATION>
    {
        public EMS_OPTION_CANCELLATION_Configuration()
        {
            
                Property(e => e.TRANSACTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESTRANSACTED)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONCODE)
                .IsUnicode(false);

            
                Property(e => e.CLIENTSEQUENCENO)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CANCTRANSACTIONNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.CANCELLATIONCOMMENT)
                .IsUnicode(false);
        }
    }
}
