using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_FIX_TAG_Configuration : EntityTypeConfiguration<EMS_BROKER_FIX_TAG>
    {
        public EMS_BROKER_FIX_TAG_Configuration()
        {
            
                Property(e => e.BROKERFIXTAGID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.TAGNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.MESSAGETYPE)
                .IsUnicode(false);

            
                Property(e => e.ORDERTYPE)
                .IsUnicode(false);

            
                Property(e => e.TIMEINFORCE)
                .IsUnicode(false);

            
                Property(e => e.DEFAULTVALUE)
                .IsUnicode(false);

            
                Property(e => e.FORMAT)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
