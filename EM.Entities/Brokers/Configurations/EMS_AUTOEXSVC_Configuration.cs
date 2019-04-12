using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_AUTOEXSVC_Configuration : EntityTypeConfiguration<EMS_AUTOEXSVC>
    {
        public EMS_AUTOEXSVC_Configuration()
        {
            
                Property(e => e.ID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTOEXID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.FTPSITE)
                .IsUnicode(false);

            
                Property(e => e.FTPUSERNAME)
                .IsUnicode(false);

            
                Property(e => e.FTPPASSWORD)
                .IsUnicode(false);

            
                Property(e => e.FTPREQUESTTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.COMMENTS)
                .IsUnicode(false);

            
                Property(e => e.ROWSLOADED)
                .HasPrecision(38, 0);

            
                Property(e => e.ESPPPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.OFFERINGPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEPERIODID)
                .HasPrecision(38, 0);
        }
    }
}
