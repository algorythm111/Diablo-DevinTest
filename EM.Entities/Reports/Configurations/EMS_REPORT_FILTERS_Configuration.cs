using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_FILTERS_Configuration : EntityTypeConfiguration<EMS_REPORT_FILTERS>
    {
        public EMS_REPORT_FILTERS_Configuration()
        {
            Property(e => e.SESSIONID)
                .IsUnicode(false);
            Property(e => e.PARAMCODE)
                .IsUnicode(false);
            Property(e => e.PARAMID)
                .HasPrecision(38, 0);
            Property(e => e.PARAMVALUE)
                .IsUnicode(false);
            Property(e => e.REPORTCODE)
                .IsUnicode(false);
        }
    }
}
