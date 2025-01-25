using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class EMS_CIMP_FILE_TYPE_CONFIG_Configuration : EntityTypeConfiguration<EMS_CIMP_FILE_TYPE_CONFIG>
    {
        public EMS_CIMP_FILE_TYPE_CONFIG_Configuration()
        {
            ToTable("EMS_CIMP_FILE_TYPE_CONFIG");

            HasKey(e => e.CIMPFILETYPECONFIGID);

            Property(e => e.CONFIGCODE)
                .IsRequired()
                .HasMaxLength(50);

            Property(e => e.ENABLED)
                .IsRequired()
                .HasMaxLength(1);

            HasRequired(e => e.EMS_CIMP_FILE_TYPE)
                .WithMany()
                .HasForeignKey(e => e.CIMPFILETYPEID)
                .WillCascadeOnDelete();
        }
    }
}
