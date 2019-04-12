using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_WEB_SITE_LOG_Configuration : EntityTypeConfiguration<EMS_WEB_SITE_LOG>
    {
        public EMS_WEB_SITE_LOG_Configuration()
        {
            
              Property(e => e.COMPANYID)
              .HasPrecision(38, 0);

            
                Property(e => e.SESSIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.URL)
                .IsUnicode(false);

            
                Property(e => e.LOGGEDINFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PARENTROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYLEVEL)
                .HasPrecision(38, 0);

            
                Property(e => e.WEBSITELAYOUTID)
                .HasPrecision(38, 0);

            
                Property(e => e.REPORTCODE)
                .IsUnicode(false);

            
                Property(e => e.REMOTEIPADDRESS)
                .IsUnicode(false);

            
                Property(e => e.BROWSERINFO)
                .IsUnicode(false);

            
                Property(e => e.ID)
                .HasPrecision(38, 0);

            
                Property(e => e.SUID)
                .IsUnicode(false);

            
                Property(e => e.APP)
                .IsUnicode(false);

            
                Property(e => e.CATEGORY)
                .IsUnicode(false);

            
                Property(e => e.SUBCATEGORY)
                .IsUnicode(false);

            
                Property(e => e.CODE)
                .IsUnicode(false);

            
                Property(e => e.KEYWORDS)
                .IsUnicode(false);

            
                Property(e => e.GEO)
                .IsUnicode(false);

            
                Property(e => e.STATUS)
                .IsUnicode(false);

            
                Property(e => e.MIMETYPE)
                .IsUnicode(false);

            
                Property(e => e.DATA)
                .IsUnicode(false);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);
        }
    }
}
