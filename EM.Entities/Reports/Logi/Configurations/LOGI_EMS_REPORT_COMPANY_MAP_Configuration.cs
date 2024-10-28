using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Logi.Configurations
{
    public class LOGI_EMS_REPORT_COMPANY_MAP_Configuration : EntityTypeConfiguration<LOGI_EMS_REPORT_COMPANY_MAP>
    {
        public LOGI_EMS_REPORT_COMPANY_MAP_Configuration()
        {

            Property(e => e.ID)
            .HasPrecision(38,0);

            Property(e => e.REPORTID)
            .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
            .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);
            
        }
    }
}
