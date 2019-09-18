using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_SEEDCAPITAL_PAYMENT"/> entity type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}"/>
    /// <seealso cref="EntityTypeConfiguration{TEntityType}"/>
    internal sealed class EMS_SEEDCAPITAL_PAYMENT_Configuration : EntityTypeConfiguration<EMS_SEEDCAPITAL_PAYMENT>
    {
        /// <summary>
        /// Default table name to map this entity to if one is not specified in the constructor.
        /// </summary>
        public const string DefaultTableName = "EMS_SEEDCAPITAL_PAYMENTS";

        public EMS_SEEDCAPITAL_PAYMENT_Configuration(string tableName = DefaultTableName)
        {
            // Table & PK mappings
            ToTable(tableName);
            HasKey(p => p.Id);

            // Property mappings
            Property(p => p.AmountAppliedToInterest).HasColumnName("APPLIEDTOINTEREST");
            Property(p => p.AmountAppliedToPrincipal).HasColumnName("APPLIEDTOPRINCIPAL");
            Property(p => p.CompanyId).HasColumnName("COMPANYID").IsRequired();
            Property(p => p.CreatedDateTime).HasColumnName("CREATEDDATETIME")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed);
            Property(p => p.EquityHolderId).HasColumnName("EQUITYHOLDERID").IsRequired();
            Property(p => p.Id).HasColumnName("ID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None).IsRequired();
            Property(p => p.IssuanceId).HasColumnName("ISSUANCEID").IsRequired();
            Property(p => p.PaymentDate).HasColumnName("PAYMENTDATE").IsRequired();
            Property(p => p.RoleId).HasColumnName("ROLEID").IsRequired();
            Property(p => p.UserId).HasColumnName("USERID").IsRequired();

            // Navigation properties
            HasRequired(p => p.EquityHolder).WithMany().HasForeignKey(p => p.EquityHolderId);
            HasRequired(p => p.Issuance).WithMany(i => i.Payments).HasForeignKey(p => p.IssuanceId);
        }
    }
}