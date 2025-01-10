using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class EMS_CIMP_COLUMN_Configuration : EntityTypeConfiguration<EMS_CIMP_COLUMN>
    {
        public EMS_CIMP_COLUMN_Configuration()
        {
            ToTable("EMS_CIMP_COLUMN");

            HasKey(e => new { e.CIMPCOLUMNID, e.CIMPFILETYPEID });

            Property(e => e.CIMPFILETYPEID)
                .IsRequired();

            Property(e => e.CODE)
                .IsRequired()
                .HasMaxLength(100);

            Property(e => e.DISPLAYNAME)
                .IsRequired()
                .HasMaxLength(200);

            Property(e => e.DATATYPE)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.REQUIRED)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.REQUIREMENTTYPE)
                .HasMaxLength(1);

            HasRequired(e => e.EMS_CIMP_FILE_TYPE)
                .WithMany()
                .HasForeignKey(e => e.CIMPFILETYPEID)
                .WillCascadeOnDelete();
        }
    }
}
