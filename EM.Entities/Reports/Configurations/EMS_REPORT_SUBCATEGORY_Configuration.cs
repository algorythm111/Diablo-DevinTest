using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_SUBCATEGORY_Configuration : EntityTypeConfiguration<EMS_REPORT_SUBCATEGORY>
    {
        public EMS_REPORT_SUBCATEGORY_Configuration()
        {
            Property(e => e.SUBCATEGORYNAME)
                .IsUnicode(false);

            Property(e => e.SUBCATEGORYID)
                .HasPrecision(38, 0);

            Property(e => e.CATEGORYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
