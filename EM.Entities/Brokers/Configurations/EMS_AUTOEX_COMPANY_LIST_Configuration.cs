using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_AUTOEX_COMPANY_LIST_Configuration : EntityTypeConfiguration<EMS_AUTOEX_COMPANY_LIST>
    {
        public EMS_AUTOEX_COMPANY_LIST_Configuration()
        {
            
                Property(e => e.AUTOEXID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXTRACTNAME)
                .IsUnicode(false);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.SQLCLASSNAME)
                .IsUnicode(false);

            
                Property(e => e.SQLPROPERTYNAME)
                .IsUnicode(false);

            
                Property(e => e.MASTERINPUTID)
                .HasPrecision(38, 0);

            
                Property(e => e.AUTOEXFILTERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.FILENAME)
                .IsUnicode(false);

            
                Property(e => e.APPROVED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SORTORDER)
                .HasPrecision(38, 0);

            
                Property(e => e.FTPREQUESTTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.APPROVALUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.TOBROKERROUTINGCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ESPPFLAG)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
