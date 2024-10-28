using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_WEB_SITE_SESSION_Configuration : EntityTypeConfiguration<BS__EMS_WEB_SITE_SESSION>
    {
        public BS__EMS_WEB_SITE_SESSION_Configuration()
        {
            
                Property(e => e.SESSIONID)
                .HasPrecision(38, 0);

                Property(e => e.LOGISESSIONID);

                Property(e => e.DATADISCOVERYSESSIONID);


            Property(e => e.SUID)
                .IsUnicode(false);

            
                Property(e => e.LOGGEDINFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.URL)
                .IsUnicode(false);

            
                Property(e => e.TIMEOUT)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYLEVEL)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.WEBSITELAYOUTID)
                .HasPrecision(38, 0);

            
                Property(e => e.PARENTROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CALLEDFROMCBA)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LOGFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.REPORTCODE)
                .IsUnicode(false);

            
                Property(e => e.REMOTEIPADDRESS)
                .IsUnicode(false);

            
                Property(e => e.BROWSERINFO)
                .IsUnicode(false);

            
                Property(e => e.CLIENTID)
                .IsUnicode(false);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERINTERFACEID)
                .HasPrecision(38, 0);

            
                //HasOptional(e => e.EMS_TMP_RPTBLDR_REPORT)
                //.WithRequired(e => e.BS__EMS_WEB_SITE_SESSION)
                //.WillCascadeOnDelete();

            
                //HasOptional(e => e.EMS_TEMP_PEER_GRP_PRICES)
                //.WithRequired(e => e.BS__EMS_WEB_SITE_SESSION)
                //.WillCascadeOnDelete();

            
                //HasOptional(e => e.EMS_UPLOAD_COMPANY)
                //.WithRequired(e => e.BS__EMS_WEB_SITE_SESSION)
                //.WillCascadeOnDelete();
        }
    }
}
