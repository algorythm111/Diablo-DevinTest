using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Logi.Configurations
{
    public class LOGI_EMS_REPORT_CATEGORY_Configuration : EntityTypeConfiguration<LOGI_EMS_REPORT_CATEGORY>
    {
        public LOGI_EMS_REPORT_CATEGORY_Configuration()
        {
            ToTable(nameof(LOGI_EMS_REPORT_CATEGORY))
                .HasKey(e => e.CATEGORYID);

            Property(e => e.CATEGORYID)
            .HasPrecision(38, 0);

            Property(e => e.CATEGORYNAME)
            .HasMaxLength(25)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

            HasMany(e => e.EMS_REPORT_RESTRICTION_CATEGORY_VALUE)
                .WithRequired(e => e.LOGI_EMS_REPORT_CATEGORY)
                .HasForeignKey(e => e.CATEGORYID);
        }
    }
}
