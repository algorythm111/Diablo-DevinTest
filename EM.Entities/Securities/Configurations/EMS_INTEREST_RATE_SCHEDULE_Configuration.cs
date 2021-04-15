using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Securities.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_INTEREST_RATE_SCHEDULE"/> type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}"/>
    internal sealed class EMS_INTEREST_RATE_SCHEDULE_Configuration : EntityTypeConfiguration<EMS_INTEREST_RATE_SCHEDULE>
    {
        public const string DefaultTableName = "EMS_INTEREST_RATE_SCHEDULE";

        public EMS_INTEREST_RATE_SCHEDULE_Configuration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName).HasKey(r => r.InterestRateScheduleId);

            // Property mappings
            Property(r => r.InterestRateScheduleId).HasColumnName("INTERESTRATESCHEDULEID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None).IsRequired();
            Property(r => r.StartDate).HasColumnName("STARTDATE").IsRequired();
            Property(r => r.ExpirationDate).HasColumnName("EXPIRATIONDATE");
            Property(r => r.InterestRate).HasColumnName("INTERESTRATE").HasPrecision(6, 4).IsRequired();
            Property(r => r.SecurityId).HasColumnName("SECURITYID").HasPrecision(38, 0).IsRequired();
        }
    }
}
