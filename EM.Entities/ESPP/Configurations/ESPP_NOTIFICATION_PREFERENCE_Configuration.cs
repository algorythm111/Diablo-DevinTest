using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_NOTIFICATION_PREFERENCE_Configuration : EntityTypeConfiguration<ESPP_NOTIFICATION_PREFERENCE>
    {
        public ESPP_NOTIFICATION_PREFERENCE_Configuration()
        {
            Property(e => e.NOTIFICATIONPREFERENCEID)
            .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
            .HasPrecision(38, 0);

            Property(e => e.ROLEID)
            .HasPrecision(38, 0);

            Property(e => e.NOTIFICATIONSENABLED)
            .HasPrecision(38, 0);

            Property(e => e.DEFAULTFROMADDRESS)
            .IsUnicode(false);

            Property(e => e.ENABLESENDTOPARTICIPANT)
            .HasPrecision(38, 0);

            Property(e => e.ENABLESENDTOROLE)
            .HasPrecision(38, 0);

            Property(e => e.ENABLESENDTOEMAIL)
            .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);
        }
    }
}
