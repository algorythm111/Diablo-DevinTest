using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_DISPLAY_PARM_GROUP_Configuration : EntityTypeConfiguration<EMS_REPORT_DISPLAY_PARM_GROUP>
    {
        public EMS_REPORT_DISPLAY_PARM_GROUP_Configuration()
        {
            Property(e => e.REPORTCODE)
                .IsUnicode(false);

            Property(e => e.PARAMETERGROUPCODE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
