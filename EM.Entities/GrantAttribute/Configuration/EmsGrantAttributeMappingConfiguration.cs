using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.GrantAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_GRANT_ATTRIBUTE_GRANT_MAPPING"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsGrantAttributeMappingConfiguration : EntityTypeConfiguration<EMS_GRANT_ATTRIBUTE_GRANT_MAPPING>
    {
        private const string DefaultTableName = "EMS_GRANT_ATTRIBUTE_GRANT_MAPPING";
        private const string Id = "ID";
        private const string CompanyId = "COMPANYID";
        private const string EquityHolderId = "EQUITYHOLDERID";
        private const string AttributeId = "GRANTATTRIBUTEID";
        private const string AttributeValue = "GRANTATTRIBUTEVALUE";
        private const string Disable = "DISABLE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_GRANT_ATTRIBUTE_GRANT_MAPPING_COMPANY_EQUITYHOLDER_GA_UK";

        public EmsGrantAttributeMappingConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.ID)
                .HasIndex(u => new { u.COMPANYID, u.EQUITYHOLDERID, u.GRANTATTRIBUTEID }).IsUnique().HasName(UniqueConstraintName);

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

            Property(v => v.EQUITYHOLDERID)
                .HasColumnName(EquityHolderId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.GRANTATTRIBUTEID)
                .HasColumnName(AttributeId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.GRANTATTRIBUTEVALUE)
                .HasColumnName(AttributeValue)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false)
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

            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.COMPANYID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LASTMODUSERID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_EQUITYHOLDER)
                .WithMany()
                .HasForeignKey(e => e.EQUITYHOLDERID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_GRANT_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.GRANTATTRIBUTEID)
                .WillCascadeOnDelete(true);
        }
    }
}
