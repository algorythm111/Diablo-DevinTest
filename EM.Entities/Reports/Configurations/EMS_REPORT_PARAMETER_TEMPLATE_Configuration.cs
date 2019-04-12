using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_PARAMETER_TEMPLATE_Configuration : EntityTypeConfiguration<EMS_REPORT_PARAMETER_TEMPLATE>
    {
        public EMS_REPORT_PARAMETER_TEMPLATE_Configuration()
        {
            Property(e => e.TEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.SORTORDER)
                .HasPrecision(38, 0);
        }
    }
}
