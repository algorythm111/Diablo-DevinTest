using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CIMP_STAGING_ROW_DETAIL_Configuration : EntityTypeConfiguration<EMS_CIMP_STAGING_ROW_DETAIL>
    {
        public EMS_CIMP_STAGING_ROW_DETAIL_Configuration()
        {
            ToTable("EMS_CIMP_STAGING_ROW_DETAIL");
            Property(e => e.CIMPSTAGINGROWDETAILID)
            .IsRequired();

            Property(e => e.TRANSFERQUEUEID)
            .IsRequired();

            Property(e => e.FILERECNUM)
            .IsRequired();

            Property(e => e.STATUS)
            .IsRequired()
            .HasMaxLength(1);

            HasRequired(e => e.EMS_TRANSFER_QUEUE)
                .WithMany()
                .HasForeignKey(e => e.TRANSFERQUEUEID)
                .WillCascadeOnDelete(true);
        }
    }
}
