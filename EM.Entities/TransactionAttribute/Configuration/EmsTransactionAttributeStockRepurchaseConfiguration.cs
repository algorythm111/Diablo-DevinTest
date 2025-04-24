using EM.Utilities.Extensions;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.TransactionAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASE"/> type.
    /// </summary>
    public class EmsTransactionAttributeStockRepurchaseConfiguration : EntityTypeConfiguration<EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASE>
    {
        private const string DefaultTableName = "EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASE";
        private const string Id = "Id";
        private const string CompanyId = "CompanyId";
        private const string RepurchaseId = "RepurchaseId";
        private const string TransactionAttributeId = "TransactionAttributeId";
        private const string TransactionAttributeValue = "TransactionAttributeValue";
        private const string Source = "Source";
        private const string LastModDateTime = "LastModDateTime";
        private const string LastModUserId = "LastModUserId";

        private const string UniqueConstraintName = "EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASE_COMPANY_GRANT_TA_UK";

        public EmsTransactionAttributeStockRepurchaseConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.CompanyId, u.RepurchaseId, u.TransactionAttributeId }).IsUnique().HasName(UniqueConstraintName);

            // Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(v => v.CompanyId)
                .HasColumnName(CompanyId)
                .IsRequired();

            Property(v => v.RepurchaseId)
                .HasColumnName(RepurchaseId)
                .IsRequired();

            Property(v => v.TransactionAttributeId)
                .HasColumnName(TransactionAttributeId)
                .IsRequired();

            Property(v => v.TransactionAttributeValue)
                .HasColumnName(TransactionAttributeValue)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.Source)
                .HasColumnName(Source)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired()
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed);

            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId);

            // Relationships
            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_STOCK_REPURCHASE)
                .WithMany()
                .HasForeignKey(e => e.RepurchaseId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_TRANSACTION_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.TransactionAttributeId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);
        }
    }
}
