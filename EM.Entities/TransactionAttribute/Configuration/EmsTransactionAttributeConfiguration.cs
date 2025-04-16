using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.TransactionAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_TRANSACTION_ATTRIBUTE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsTransactionAttributeConfiguration : EntityTypeConfiguration<EMS_TRANSACTION_ATTRIBUTE>
    {
        private const string DefaultTableName = "EMS_TRANSACTION_ATTRIBUTE";
        private const string Id = "TRANSACTIONATTRIBUTEID";
        private const string CompanyId = "COMPANYID";
        private const string AttributeName = "ATTRIBUTENAME";
        private const string Description = "DESCRIPTION";
        private const string DisplayOrder = "DISPLAYORDER";
        private const string Disable = "DISABLE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";
        private const string TransactionAttributeDataTypeId = "TRANATTRIBUTEDATATPEID";

        private const string UniqueConstraintName = "EMS_TRANSACTION_ATTRIBUTE_COMPANY_ATTRIBUTENAME_UK";

        public EmsTransactionAttributeConfiguration(string tableName = DefaultTableName)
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

            Property(v => v.TransactionAttributeDataTypeId)
                .HasColumnName(TransactionAttributeDataTypeId)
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

            HasRequired(e => e.EMS_TRANSACTION_ATTRIBUTE_DATATYPE)
                .WithMany()
                .HasForeignKey(e => e.TransactionAttributeDataTypeId);
        }
    }
}
