using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_PARAMETER_GROUP1_Configuration : EntityTypeConfiguration<EMS_REPORT_PARAMETER_GROUP1>
    {
        public EMS_REPORT_PARAMETER_GROUP1_Configuration()
        {
            Property(e => e.PARAMETERGROUPID)
                .HasPrecision(38, 0);

            Property(e => e.PARAMETERGROUPCODE)
                .IsUnicode(false);

            Property(e => e.TEMPLATEID)
                .HasPrecision(38, 0);

            Property(e => e.PARAMETERGROUPNAME)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.SORTORDER)
                .HasPrecision(38, 0);

        }
    }
}
