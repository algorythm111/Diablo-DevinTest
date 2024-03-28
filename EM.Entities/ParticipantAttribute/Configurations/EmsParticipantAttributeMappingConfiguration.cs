using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ParticipantAttribute.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EmsParticipantAttributeMapping"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsParticipantAttributeMappingConfiguration : EntityTypeConfiguration<EmsParticipantAttributeMapping>
    {
        private const string DefaultTableName = "EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING";
        private const string Id = "ID";
        private const string CompanyId = "COMPANYID";
        private const string EquityHolderId = "EQUITYHOLDERID";
        private const string AttributeId = "PARTICIPANTATTRIBUTEID";
        private const string AttributeValue = "PARTICIPANTATTRIBUTEVALUE";
        private const string AsOfDate = "ASOFDATE";
        private const string Disable = "DISABLE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING_COMPANY_EQUITYHOLDER_PA_UK";

        public EmsParticipantAttributeMappingConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.CompanyId, u.EquityHolderId, u.AttributeId }).IsUnique().HasName(UniqueConstraintName);

            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.CompanyId)
                .HasColumnName(CompanyId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.EquityHolderId)
                .HasColumnName(EquityHolderId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.AttributeId)
                .HasColumnName(AttributeId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.AttributeValue)
                .HasColumnName(AttributeValue)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.AsOfDate)
                .HasColumnName(AsOfDate);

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

            HasRequired(e => e.BsEmsCompany)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BsEmsUser)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EmsEquityHolder)
                .WithMany()
                .HasForeignKey(e => e.EquityHolderId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EmsParticipantAttribute)
                .WithMany()
                .HasForeignKey(e => e.AttributeId)
                .WillCascadeOnDelete(true);

            HasMany(e => e.AttributeHistories)
                .WithRequired(r => r.AttributeMapping)
                .HasForeignKey(k => k.AttributeMappingId);
        }
    }
}
