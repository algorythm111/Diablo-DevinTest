using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_COLUMN_GROUP_Configuration : EntityTypeConfiguration<EMS_REPORT_COLUMN_GROUP>
    {
        public EMS_REPORT_COLUMN_GROUP_Configuration()
        {
            Property(e => e.GROUPID)
                .HasPrecision(38, 0);

            Property(e => e.GROUPNAME)
                .IsUnicode(false);

            Property(e => e.COLUMNLIST)
                .IsUnicode(false);
        }
    }
}
