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
        private const string GrantAttributeDataTypeId = "GRANTATTRIBUTEDATATYPEID";
        private const string ListValue = "LISTVALUE";

        private const string UniqueConstraintName = "EMS_GRANT_ATTRIBUTE_COMPANY_ATTRIBUTENAME_UK";

        public EmsGrantAttributeConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.CompanyId, u.AttributeName }).IsUnique().HasName(UniqueConstraintName);

            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(v => v.CompanyId)
                .HasColumnName(CompanyId)
                .HasPrecision(38, 0)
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

            Property(v => v.DisplayOrder)
                .HasColumnName(DisplayOrder)
                .IsRequired();

            Property(v => v.Disable)
                .HasColumnName(Disable)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.GrantAttributeDataTypeId)
                .HasColumnName(GrantAttributeDataTypeId)
                .IsRequired();

            Property(v => v.ListValue)
               .HasColumnName(ListValue)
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
                .HasPrecision(38, 0);

            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);

            HasRequired(e => e.EMS_GRANT_ATTRIBUTE_DATATYPE)
                .WithMany()
                .HasForeignKey(e => e.GrantAttributeDataTypeId);

            HasMany(e => e.EMS_GRANT_ATTRIBUTE_LIST_VALUE)
                .WithRequired(r => r.EMS_GRANT_ATTRIBUTE)
                .HasForeignKey(k => k.GrantAttributeId);

            HasMany(e => e.EMS_GRANT_ATTRIBUTE_OPTION_GRANT)
                .WithRequired(r => r.EMS_GRANT_ATTRIBUTE)
                .HasForeignKey(k => k.GrantAttributeId);

            HasMany(e => e.EMS_GRANT_ATTRIBUTE_RS_AWARD)
                .WithRequired(r => r.EMS_GRANT_ATTRIBUTE)
                .HasForeignKey(k => k.GrantAttributeId);

            HasMany(e => e.EMS_TERM_RULE_QLF_COND)
                .WithRequired(c => c.GrantAttribute)
                .HasForeignKey(c => c.GRANTATTRIBUTEID);
        }
    }
}
