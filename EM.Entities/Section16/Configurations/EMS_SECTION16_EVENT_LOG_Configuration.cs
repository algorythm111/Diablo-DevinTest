using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Section16.Configurations
{
    public class EMS_SECTION16_EVENT_LOG_Configuration : EntityTypeConfiguration<EMS_SECTION16_EVENT_LOG>
    {
        public EMS_SECTION16_EVENT_LOG_Configuration()
        {
            
                Property(e => e.SECTION16EVENTLOGID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.FORMTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TRANSACTIONTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TRANSACTIONTYPE)
                .IsUnicode(false);

            
                Property(e => e.TRANSACTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESTRANSACTED)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
