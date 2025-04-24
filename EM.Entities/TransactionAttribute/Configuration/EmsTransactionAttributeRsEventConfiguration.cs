using EM.Utilities.Extensions;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.TransactionAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_TRANSACTION_ATTRIBUTE_RS_EVENT"/> type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsTransactionAttributeRsEventConfiguration : EntityTypeConfiguration<EMS_TRANSACTION_ATTRIBUTE_RS_EVENT>
    {
        private const string DefaultTableName = "EMS_TRANSACTION_ATTRIBUTE_RS_EVENT";
        private const string Id = "ID";
        private const string CompanyId = "COMPANYID";
        private const string RsTaxableEventId = "RSTAXABLEEVENTID";
        private const string TransactionAttributeId = "TRANSACTIONATTRIBUTEID";
        private const string TransactionAttributeValue = "TRANSACTIONATTRIBUTEVALUE";
        private const string Source = "SOURCE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_TRANSACTION_ATTRIBUTE_RS_EVENT_COMPANY_EVENT_TA_UK";

        public EmsTransactionAttributeRsEventConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.CompanyId, u.RsTaxableEventId, u.TransactionAttributeId }).IsUnique().HasName(UniqueConstraintName);

            // Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(v => v.CompanyId)
                .HasColumnName(CompanyId)
                .IsRequired();

            Property(v => v.RsTaxableEventId)
                .HasColumnName(RsTaxableEventId)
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
                .WithMany(e => e.EMS_TRANSACTION_ATTRIBUTE_RS_EVENT)
                .HasForeignKey(e => e.CompanyId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_TRANSACTION_ATTRIBUTE)
                .WithMany(e => e.EMS_TRANSACTION_ATTRIBUTE_RS_EVENTS)
                .HasForeignKey(e => e.TransactionAttributeId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany(e => e.EMS_TRANSACTION_ATTRIBUTE_RS_EVENT)
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);
        }
    }
}
