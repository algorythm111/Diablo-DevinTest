using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EmsVariableInterestRate"/> type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}"/>
    internal sealed class EmsVariableInterestRateConfiguration : EntityTypeConfiguration<EmsVariableInterestRate>
    {
        public const string DefaultTableName = "EMS_VARIABLEINTERESTRATES";

        public EmsVariableInterestRateConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName).HasKey(r => r.Id);

            // Property mappings
            Property(r => r.From).HasColumnName("FROMDATE").IsRequired();
            Property(r => r.Id).HasColumnName("ID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None)
                .HasPrecision(38, 0).IsRequired();
            Property(r => r.Rate).HasColumnName("INTERESTRATE").HasPrecision(6, 4).IsRequired();
            Property(r => r.SecurityId).HasColumnName("SECURITYID").HasPrecision(38, 0).IsRequired();
            Property(r => r.To).HasColumnName("TODATE").IsRequired();
        }
    }
}