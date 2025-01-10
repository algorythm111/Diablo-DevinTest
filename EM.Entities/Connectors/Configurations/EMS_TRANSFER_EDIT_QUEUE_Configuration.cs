using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_TRANSFER_EDIT_QUEUE_Configuration : EntityTypeConfiguration<EMS_TRANSFER_EDIT_QUEUE>
    {
        public EMS_TRANSFER_EDIT_QUEUE_Configuration()
        {
            ToTable("EMS_TRANSFER_EDIT_QUEUE");

            HasKey(e => e.TRANSFEREDITQUEUEID);

            Property(e => e.TRANSFEREDITQUEUEID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(e => e.TRANSFERQUEUEID)
                .IsRequired();

            Property(e => e.STATEID)
                .IsRequired();

            Property(e => e.QUEUETIMESTAMP)
                .IsRequired();

            Property(e => e.REQUESTTYPE)
                .IsRequired()
                .HasMaxLength(1);

            HasRequired(e => e.EMS_TRANSFER_QUEUE)
                .WithMany(q => q.EMS_TRANSFER_EDIT_QUEUE)
                .HasForeignKey(e => e.TRANSFERQUEUEID)
                .WillCascadeOnDelete(true);

            HasOptional(e => e.BS__EMS_USER_REQUESTEDBY)
                .WithMany()
                .HasForeignKey(e => e.REQUESTEDBY)
                .WillCascadeOnDelete(false);

            HasRequired(e => e.EMS_TRANSFER_QUEUE_STATE)
                .WithMany()
                .HasForeignKey(e => e.STATEID)
                .WillCascadeOnDelete(false);
        }
    }
}
