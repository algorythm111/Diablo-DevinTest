using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Logi.Configurations
{
    public class LOGI_EMS_REPORT_SUBCATEGORY_Configuration : EntityTypeConfiguration<LOGI_EMS_REPORT_SUBCATEGORY>
    {
        public LOGI_EMS_REPORT_SUBCATEGORY_Configuration()
        {
            Property(e => e.SUBCATEGORYID)
            .HasPrecision(38, 0);

            Property(e => e.CATEGORYID)
            .HasPrecision(38, 0);

            Property(e => e.SUBCATEGORYNAME)
            .HasMaxLength(50)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);
            
        }
    }
}
