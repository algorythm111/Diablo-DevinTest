using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Logi.Configurations
{
    public class LOGI_EMS_REPORT_CAT_SUBCAT_MAP_Configuration : EntityTypeConfiguration<LOGI_EMS_REPORT_CAT_SUBCAT_MAP>
    {
        public LOGI_EMS_REPORT_CAT_SUBCAT_MAP_Configuration()
        {

            Property(e => e.ID)
            .HasPrecision(38,0);

            Property(e => e.REPORTID)
            .HasPrecision(38, 0);

            Property(e => e.CATEGORYID)
            .HasPrecision(38, 0);

            Property(e => e.SUBCATEGORYID)
            .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);
            
        }
    }
}
