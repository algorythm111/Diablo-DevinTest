using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_ERROR_LOG_Configuration : EntityTypeConfiguration<EMS_REPORT_ERROR_LOG>
    {
        public EMS_REPORT_ERROR_LOG_Configuration()
        {
            Property(e => e.LOGID)
                .HasPrecision(38, 0);

            Property(e => e.JOBID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.REPORTCODE).IsUnicode(false);

            Property(e => e.GRANTNUMBER).IsUnicode(false);

            Property(e => e.PARAMS).IsUnicode(false);

            Property(e => e.MSG).IsUnicode(false);
            
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            Property(e => e.REPORTID)
                .IsUnicode(false);

        }
    }
}
