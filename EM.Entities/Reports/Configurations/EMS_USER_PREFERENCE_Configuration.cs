using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_USER_PREFERENCE_Configuration : EntityTypeConfiguration<EMS_USER_PREFERENCE>
    {
        public EMS_USER_PREFERENCE_Configuration()
        {
            Property(e => e.USERPREFERENCEID)
                .HasPrecision(38, 0);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.USERPREFERENCETYPEID)
                .HasPrecision(38, 0);

            Property(e => e.USERPREFERENCEKEY)
                .IsUnicode(false);

            Property(e => e.USERPREFERENCEVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
