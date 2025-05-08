using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class EMS_CIMP_FILE_TYPE_CATEGORY_CONFIGURATION : EntityTypeConfiguration<EMS_CIMP_FILE_TYPE_CATEGORY>
    {
        public EMS_CIMP_FILE_TYPE_CATEGORY_CONFIGURATION()
        {
            ToTable("EMS_CIMP_FILE_TYPE_CATEGORY");

            HasKey(e => e.CIMPCATEGORYID);

            Property(e => e.CODE)
                .IsRequired()
                .HasMaxLength(100);

            Property(e => e.DISPLAYNAME)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
