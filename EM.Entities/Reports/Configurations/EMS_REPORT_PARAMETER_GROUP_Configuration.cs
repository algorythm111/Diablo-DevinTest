using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_PARAMETER_GROUP_Configuration : EntityTypeConfiguration<EMS_REPORT_PARAMETER_GROUP>
    {
        public EMS_REPORT_PARAMETER_GROUP_Configuration()
        {
            Property(e => e.PARAMETERGROUPCODE)
                .IsUnicode(false);

            Property(e => e.PARAMETERGROUPNAME)
                .IsUnicode(false);

            Property(e => e.PRIORITYORDER)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
