using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Logi.Configurations
{
    public class LOGI_REPORT_EMS_USER_PREFERENCE_Configuration : EntityTypeConfiguration<LOGI_REPORT_EMS_USER_PREFERENCE>
    {
        public LOGI_REPORT_EMS_USER_PREFERENCE_Configuration()
        {

            Property(e => e.USERPREFERENCEID)
            .HasPrecision(38,0);

            Property(e => e.USERID)
            .HasPrecision(38, 0);

            Property(e => e.ROLEID)
            .HasPrecision(38, 0);

            Property(e => e.USERPREFERENCETYPEID)
            .HasPrecision(38, 0);

            Property(e => e.USERREPORTPREFERENCEID)
            .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

        }
    }
}
