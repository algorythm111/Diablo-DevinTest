using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class EMS_CIMP_FILE_TYPE_Configuration : EntityTypeConfiguration<EMS_CIMP_FILE_TYPE>
    {
        public EMS_CIMP_FILE_TYPE_Configuration()
        {
            ToTable("EMS_CIMP_FILE_TYPE");

            HasKey(e => e.CIMPFILETYPEID);

            Property(e => e.CODE)
                .IsRequired()
                .HasMaxLength(100);

            Property(e => e.DISPLAYNAME)
                .IsRequired()
                .HasMaxLength(200);

            Property(e => e.LAYOUTTYPE)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.CONNECTORFILEDATATYPEID)
                .IsRequired()
                .HasPrecision(19, 0);

            Property(e => e.CONNECTORFILEID)
                .IsRequired()
                .HasPrecision(19, 0);

            HasRequired(e => e.EMS_CONNECTOR_FILE_DATATYPE)
                .WithMany()
                .HasForeignKey(e => e.CONNECTORFILEDATATYPEID)
                .WillCascadeOnDelete();

            HasRequired(e => e.EMS_CONNECTOR_FILE)
                .WithMany()
                .HasForeignKey(e => e.CONNECTORFILEID)
                .WillCascadeOnDelete();

            HasRequired(e => e.EMS_CIMP_FILE_TYPE_CATEGORY)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .WillCascadeOnDelete();
        }
    }
}
