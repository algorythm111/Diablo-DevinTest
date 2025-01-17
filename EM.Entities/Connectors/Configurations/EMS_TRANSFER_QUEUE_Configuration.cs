using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_TRANSFER_QUEUE_Configuration : EntityTypeConfiguration<EMS_TRANSFER_QUEUE>
    {
        public EMS_TRANSFER_QUEUE_Configuration()
        {
            Property(e => e.TRANSFERQUEUEID)
            .HasPrecision(38, 0);

            Property(e => e.CONNECTORCOMPANYFILEID)
            .HasPrecision(38, 0);

            Property(e => e.TRANSFERTYPECODE)
            .IsUnicode(false);

            Property(e => e.MANUALLYQUEUED)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.HOSTNAME)
            .IsUnicode(false);

            Property(e => e.USERNAME)
            .IsUnicode(false);

            Property(e => e.RETRYCOUNT)
            .HasPrecision(38, 0);

            Property(e => e.SOURCECODE)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.DESTINATIONCODE)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.COMMENTS)
            .IsUnicode(false);

            Property(e => e.RECORDSTRANSFERRED)
            .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

            Property(e => e.RUNID)
            .HasPrecision(38, 0);

            Property(e => e.QUEUESTATEID)
            .HasPrecision(38, 0);

            Property(e => e.CREATEDBY)
            .HasPrecision(38, 0);

            Property(e => e.RECORDSREAD)
            .HasPrecision(38, 0);

            Property(e => e.CIMPLAYOUTID)
            .HasPrecision(38, 0);

            HasMany(e => e.EMS_BROKER_VALIDATION_ERROR)
                .WithOptional(e => e.EMS_TRANSFER_QUEUE)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_TRANSFER_EDIT_QUEUE)
                .WithRequired(e => e.EMS_TRANSFER_QUEUE)
                .HasForeignKey(e => e.TRANSFERQUEUEID)
                .WillCascadeOnDelete(true);

            HasMany(e => e.EMS_TRANSFER_EVENT_LOG)
            .WithOptional(e => e.EMS_TRANSFER_QUEUE)
            .WillCascadeOnDelete();

            HasOptional(e => e.BS__EMS_USER_CREATEDBY)
               .WithMany()
               .HasForeignKey(e => e.CREATEDBY)
               .WillCascadeOnDelete(false);

            //HasOptional(e => e.EMS_CIMP_LAYOUT)
            //    .WithMany()
            //    .HasForeignKey(e => e.CIMPLAYOUTID)
            //    .WillCascadeOnDelete(false);
        }
    }
}
