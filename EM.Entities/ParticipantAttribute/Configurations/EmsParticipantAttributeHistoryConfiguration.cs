using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ParticipantAttribute.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EmsParticipantAttributeHistory"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsParticipantAttributeHistoryConfiguration : EntityTypeConfiguration<EmsParticipantAttributeHistory>
    {
        private const string DefaultTableName = "EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY";
        private const string Id = "ID";
        private const string AttributeMappingId = "PARTICIPANTATTRIBUTEMAPPINGID";
        private const string AttributeValue = "PARTICIPANTATTRIBUTEVALUE";
        private const string AsOfDate = "ASOFDATE";
        private const string Disable = "DISABLE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        public EmsParticipantAttributeHistoryConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id);

            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.AttributeMappingId)
                .HasColumnName(AttributeMappingId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.AttributeValue)
                .HasColumnName(AttributeValue)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.AsOfDate)
                .HasColumnName(AsOfDate)
               .IsRequired();

            Property(v => v.Disable)
                .HasColumnName(Disable)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Ignore(i => i.Source);

            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0)
                .IsRequired();

            HasRequired(e => e.AttributeMapping)
                .WithMany()
                .HasForeignKey(e => e.AttributeMappingId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BsEmsUser)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(true);
        }
    }
}
