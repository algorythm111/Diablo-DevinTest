using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_USER_PREFERENCE_TYPE_Configuration : EntityTypeConfiguration<EMS_USER_PREFERENCE_TYPE>
    {
        public EMS_USER_PREFERENCE_TYPE_Configuration()
        {
            Property(e => e.USERPREFERENCETYPEID)
                .HasPrecision(38, 0);

            Property(e => e.USERPREFERENCEDESCRIPTION)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
