using EM.Utilities.Extensions;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.TransactionAttribute.Configuration
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE"/> type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsTransactionAttributeOptionExerciseConfiguration : EntityTypeConfiguration<EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE>
    {
        private const string DefaultTableName = "EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE";
        private const string Id = "ID";
        private const string CompanyId = "COMPANYID";
        private const string ExerciseId = "EXERCISEID";
        private const string TransactionAttributeId = "TRANSACTIONATTRIBUTEID";
        private const string TransactionAttributeValue = "TRANSACTIONATTRIBUTEVALUE";
        private const string Source = "SOURCE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE_COMPANY_GRANT_TA_UK";

        public EmsTransactionAttributeOptionExerciseConfiguration(string tableName = DefaultTableName)
        {
            //Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.CompanyId, u.ExerciseId, u.TransactionAttributeId }).IsUnique().HasName(UniqueConstraintName);

            // Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(v => v.CompanyId)
                .HasColumnName(CompanyId)
                .IsRequired();

            Property(v => v.ExerciseId)
                .HasColumnName(ExerciseId)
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
                .IsRequired();

            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId);

            // Relationships
            HasRequired(e => e.BS__EMS_COMPANY)
               .WithMany(e => e.EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE)
               .HasForeignKey(e => e.CompanyId)
               .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_TRANSACTION_ATTRIBUTE)
                .WithMany(e => e.EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISES)
                .HasForeignKey(e => e.TransactionAttributeId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
               .WithMany(e => e.EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE)
               .HasForeignKey(e => e.LastModUserId)
               .WillCascadeOnDelete(false);
        }
    }
}
