using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.GrantAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_GRANT_ATTRIBUTE_AWARD_MAPPING"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsGrantAttributeAwardMappingConfiguration : EntityTypeConfiguration<EMS_GRANT_ATTRIBUTE_AWARD_MAPPING>
    {
        private const string DefaultTableName = "EMS_GRANT_ATTRIBUTE_AWARD_MAPPING";
        private const string Id = "ID";
        private const string CompanyId = "COMPANYID";
        private const string AwardId = "AwardId";
        private const string AttributeId = "GRANTATTRIBUTEID";
        private const string AttributeValue = "GRANTATTRIBUTEVALUE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_GRANT_ATTRIBUTE_AWARD_MAPPING_COMPANY_GRANT_GA_UK";

        public EmsGrantAttributeAwardMappingConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.CompanyId, u.AwardId, u.GrantAttributeId }).IsUnique().HasName(UniqueConstraintName);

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

            Property(v => v.AwardId)
                .HasColumnName(AwardId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.GrantAttributeId)
                .HasColumnName(AttributeId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.GrantAttributeValue)
                .HasColumnName(AttributeValue)
                .HasMaxLength(100)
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

            HasRequired(e => e.EMS_AWARD)
                .WithMany()
                .HasForeignKey(e => e.AwardId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);

            HasRequired(e => e.EMS_GRANT_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.GrantAttributeId)
                .WillCascadeOnDelete(true);
        }
    }
}
