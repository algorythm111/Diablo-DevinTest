using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ParticipantAttribute.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsParticipantAttributeHistoryConfiguration : EntityTypeConfiguration<EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
    {
        private const string DefaultTableName = "EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY";
        private const string Id = "ID";
        private const string AttributeMappingId = "PARTICIPANTATTRIBUTEMAPPINGID";
        private const string AttributeValue = "PARTICIPANTATTRIBUTEVALUE";
        private const string AsOfDate = "ASOFDATE";
        private const string Disable = "DISABLE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY_MAPPING_VALUE_ASOFDATE_UK";
        public EmsParticipantAttributeHistoryConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.ID)
                .HasIndex(u => new { u.PARTICIPANTATTRIBUTEMAPPINGID, u.PARTICIPANTATTRIBUTEVALUE, u.ASOFDATE })
                .IsUnique().HasName(UniqueConstraintName);

            //Property Mappings
            Property(e => e.ID)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.PARTICIPANTATTRIBUTEMAPPINGID)
                .HasColumnName(AttributeMappingId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.PARTICIPANTATTRIBUTEVALUE)
                .HasColumnName(AttributeValue)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.ASOFDATE)
                .HasColumnName(AsOfDate)
               .IsRequired();

            Property(v => v.DISABLE)
                .HasColumnName(Disable)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Ignore(i => i.SOURCE);

            Property(v => v.LASTMODDATETIME)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            Property(v => v.LASTMODUSERID)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0)
                .IsRequired();

            HasRequired(e => e.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING)
                .WithMany()
                .HasForeignKey(e => e.PARTICIPANTATTRIBUTEMAPPINGID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LASTMODUSERID)
                .WillCascadeOnDelete(true);
        }
    }
}
