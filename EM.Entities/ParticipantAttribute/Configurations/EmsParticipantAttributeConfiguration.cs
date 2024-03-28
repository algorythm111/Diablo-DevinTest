using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ParticipantAttribute.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_PARTICIPANT_ATTRIBUTE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsParticipantAttributeConfiguration : EntityTypeConfiguration<EMS_PARTICIPANT_ATTRIBUTE>
    {
        private const string DefaultTableName = "EMS_PARTICIPANT_ATTRIBUTE";
        private const string Id = "ID";
        private const string CompanyId = "COMPANYID";
        private const string AttributeName = "ATTRIBUTENAME";
        private const string Description = "DESCRIPTION";
        private const string IsTracked = "ISTRACKED";
        private const string DisplayOrder = "DISPLAYORDER";
        private const string SecurityMatrixEnabled = "SECURITYMATRIXENABLED";
        private const string Disable = "DISABLE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_PARTICIPANT_ATTRIBUTE_COMPANY_ATTRIBUTENAME_UK";

        public EmsParticipantAttributeConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.ID)
                .HasIndex(u => new { u.COMPANYID, u.ATTRIBUTENAME }).IsUnique().HasName(UniqueConstraintName);

            //Property Mappings
            Property(e => e.ID)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.COMPANYID)
                .HasColumnName(CompanyId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.ATTRIBUTENAME)
                .HasColumnName(AttributeName)
                .HasMaxLength(50)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.DESCRIPTION)
                .HasColumnName(Description)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.ISTRACKED)
                .HasColumnName(IsTracked)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.DISPLAYORDER)
                .HasColumnName(DisplayOrder)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.SECURITYMATRIXENABLED)
                .HasColumnName(SecurityMatrixEnabled)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.DISABLE)
                .HasColumnName(Disable)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Ignore(i => i.SOURCE);

            Property(v => v.LASTMODDATETIME)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            Property(v => v.LASTMODUSERID)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0)
                .IsRequired();

            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.COMPANYID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LASTMODUSERID)
                .WillCascadeOnDelete(true);

            HasMany(e => e.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS)
                .WithRequired(r => r.EMS_PARTICIPANT_ATTRIBUTE)
                .HasForeignKey(k => k.PARTICIPANTATTRIBUTEID);
        }
    }
}
