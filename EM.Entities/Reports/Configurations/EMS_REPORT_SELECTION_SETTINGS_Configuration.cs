using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_SELECTION_SETTINGS_Configuration : EntityTypeConfiguration<EMS_REPORT_SELECTION_SETTINGS>
    {
        public EMS_REPORT_SELECTION_SETTINGS_Configuration()
        {
            Property(e => e.SELECTIONSETTINGSNAME)
                .IsUnicode(false);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.SETTINGSXML)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
