using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_PARAMETER_Configuration : EntityTypeConfiguration<EMS_REPORT_PARAMETER>
    {
        public EMS_REPORT_PARAMETER_Configuration()
        {
            Property(e => e.REPORTCODE)
                   .IsUnicode(false);

            Property(e => e.PARAMNAME)
                .IsUnicode(false);

            Property(e => e.PARAMTYPE)
                .IsUnicode(false);

            Property(e => e.PARAMVALUE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
