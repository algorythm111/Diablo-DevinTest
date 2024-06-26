using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.GrantAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_GRANT_ATTRIBUTE_DATATYPE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsGrantAttributeDataTypeConfiguration : EntityTypeConfiguration<EMS_GRANT_ATTRIBUTE_DATATYPE>
    {
        private const string DefaultTableName = "EMS_GRANT_ATTRIBUTE_DATATYPE";
        private const string Id = "ID";
        private const string Code = "CODE";
        private const string Name = "NAME";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueCodeConstraintName = "EMS_GRANT_ATTRIBUTE_DATATYPE_CODE_UK";
        private const string UniqueNameConstraintName = "EMS_GRANT_ATTRIBUTE_DATATYPE_NAME_UK";

        public EmsGrantAttributeDataTypeConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.Code }).IsUnique()
                .HasName(UniqueCodeConstraintName);

            ToTable(tableName)
                .HasIndex(u => new { u.Name }).IsUnique()
                .HasName(UniqueNameConstraintName);

            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.Code)
                .HasColumnName(Code)
                .HasMaxLength(5)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.Name)
                .HasColumnName(Name)
                .HasMaxLength(50)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();
            
            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);
        }
    }
}
