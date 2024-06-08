using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.GrantAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_GRANT_ATTRIBUTE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsGrantAttributeConfiguration : EntityTypeConfiguration<EMS_GRANT_ATTRIBUTE>
    {
        private const string DefaultTableName = "EMS_GRANT_ATTRIBUTE";
        private const string Id = "GRANTATTRIBUTEID";
        private const string CompanyId = "COMPANYID";
        private const string AttributeName = "ATTRIBUTENAME";
        private const string Description = "DESCRIPTION";
        private const string DisplayOrder = "DISPLAYORDER";
        private const string Disable = "DISABLE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_GRANT_ATTRIBUTE_COMPANY_ATTRIBUTENAME_UK";

        public EmsGrantAttributeConfiguration(string tableName = DefaultTableName)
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

            Property(v => v.DISPLAYORDER)
                .HasColumnName(DisplayOrder)
                .HasPrecision(38, 0)
                .IsRequired();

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

            HasMany(e => e.EMS_GRANT_ATTRIBUTE_GRANT_MAPPING)
                .WithRequired(r => r.EMS_GRANT_ATTRIBUTE)
                .HasForeignKey(k => k.GRANTATTRIBUTEID);
        }
    }
}
