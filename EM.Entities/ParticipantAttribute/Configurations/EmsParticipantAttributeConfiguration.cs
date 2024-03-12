using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ParticipantAttribute.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EmsParticipantAttribute"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsParticipantAttributeConfiguration : EntityTypeConfiguration<EmsParticipantAttribute>
    {
        private const string DefaultTableName = "EMS_PARTICIPANT_ATTRIBUTE";
        private const string Id = "ID";
        private const string CompanyId = "COMPANYID";
        private const string Code = "CODE";
        private const string AttributeName = "ATTRIBUTENAME";
        private const string Description = "DESCRIPTION";
        private const string IsTracked = "ISTRACKED";
        private const string DisplayOrder = "DISPLAYORDER";
        private const string SecurityMatrixEnabled = "SECURITYMATRIXENABLED";
        private const string Disable = "DISABLE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_PARTICIPANT_ATTRIBUTE_COMPANY_CODE_UK";

        public EmsParticipantAttributeConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.CompanyId, u.Code }).IsUnique().HasName(UniqueConstraintName);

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

            Property(v => v.Code)
                .HasColumnName(Code)
                .HasMaxLength(10)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.AttributeName)
                .HasColumnName(AttributeName)
                .HasMaxLength(50)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.Description)
                .HasColumnName(Description)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.IsTracked)
                .HasColumnName(IsTracked)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.DisplayOrder)
                .HasColumnName(DisplayOrder)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.SecurityMatrixEnabled)
                .HasColumnName(SecurityMatrixEnabled)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.Disable)
                .HasColumnName(Disable)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0)
                .IsRequired();

            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(true);
        }
    }
}
