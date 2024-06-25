using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.GrantAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_GRANT_ATTRIBUTE_LIST_VALUE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsGrantAttributeListValueConfiguration : EntityTypeConfiguration<EMS_GRANT_ATTRIBUTE_LIST_VALUE>
    {
        private const string DefaultTableName = "EMS_GRANT_ATTRIBUTE_LIST_VALUE";
        private const string Id = "ID";
        private const string GrantAttributeId = "GRANTATTRIBUTEID";
        private const string Value = "VALUE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";
        private const string UniqueConstraintName = "EMS_GRANT_ATTRIBUTE_LIST_VALUE_GRANT_ATTRIBUTE_VALUE_UK";

        public EmsGrantAttributeListValueConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.GrantAttributeId, u.Value }).IsUnique().HasName(UniqueConstraintName);

            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.GrantAttributeId)
                .HasColumnName(GrantAttributeId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.Value)
                .HasColumnName(Value)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);

            HasRequired(e => e.EMS_GRANT_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.GrantAttributeId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);
        }
    }
}
