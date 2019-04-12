using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_FIX_BROKER_SESSION_Configuration : EntityTypeConfiguration<EMS_FIX_BROKER_SESSION>
    {
        public EMS_FIX_BROKER_SESSION_Configuration()
        {
            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SESSIONID)
                .IsUnicode(false);

            
                Property(e => e.HOSTIP)
                .IsUnicode(false);

            
                Property(e => e.PORTNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.SENDERCOMPID)
                .IsUnicode(false);

            
                Property(e => e.TARGETCOMPID)
                .IsUnicode(false);

            
                Property(e => e.DELIVERTOCOMPID)
                .IsUnicode(false);

            
                Property(e => e.EXCHANGEID)
                .IsUnicode(false);

            
                Property(e => e.ACTIVEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.APPLICATIONID)
                .IsUnicode(false);

            
                Property(e => e.DELIVERTOSUBID)
                .IsUnicode(false);
        }
    }
}
