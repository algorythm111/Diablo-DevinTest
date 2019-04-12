using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_GROUP_VISIBILITY_Configuration : EntityTypeConfiguration<EMS_REPORT_GROUP_VISIBILITY>
    {
        public EMS_REPORT_GROUP_VISIBILITY_Configuration()
        {
            Property(e => e.REPORTCODE)
                .IsUnicode(false);

            Property(e => e.GROUPID)
                .HasPrecision(38, 0);

            Property(e => e.ISVISIBLEDEFAULT)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
