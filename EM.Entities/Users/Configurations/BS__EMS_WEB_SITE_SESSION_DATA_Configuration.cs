using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_WEB_SITE_SESSION_DATA_Configuration : EntityTypeConfiguration<BS__EMS_WEB_SITE_SESSION_DATA>
    {
        public BS__EMS_WEB_SITE_SESSION_DATA_Configuration()
        {
            Property(e => e.SESSIONID)
                .HasPrecision(38, 0);

            Property(e => e.DATAGROUP)
                .IsUnicode(false);

            Property(e => e.DATAKEY)
                .IsUnicode(false);

            Property(e => e.DATAVALUE)
                .IsUnicode(false);

            Property(e => e.SEQUENCENUM)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
