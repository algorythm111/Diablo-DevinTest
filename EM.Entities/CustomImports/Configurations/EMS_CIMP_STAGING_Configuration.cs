using System.Data.Entity.ModelConfiguration;
using System.Web.UI.WebControls;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CIMP_STAGING_Configuration : EntityTypeConfiguration<EMS_CIMP_STAGING>
    {
        public EMS_CIMP_STAGING_Configuration()
        {
            ToTable("EMS_CIMP_STAGING");

            Property(e => e.CIMPSTAGINGID)
            .IsRequired();

            Property(e => e.TRANSFERQUEUEID)
            .IsRequired();

            Property(e => e.FILERECNUM)
            .IsRequired();

            Property(e => e.CIMPLAYOUTCOLUMNID)
            .IsRequired();

            Property(e => e.VALUE)
            .IsOptional()
            .HasMaxLength(2000);

            HasRequired(e => e.EMS_TRANSFER_QUEUE)
                .WithMany()
                .HasForeignKey(e => e.TRANSFERQUEUEID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_CIMP_LAYOUT_COLUMN)
                .WithMany()
                .HasForeignKey(e => e.CIMPLAYOUTCOLUMNID)
                .WillCascadeOnDelete(true);
        }
    }
}
