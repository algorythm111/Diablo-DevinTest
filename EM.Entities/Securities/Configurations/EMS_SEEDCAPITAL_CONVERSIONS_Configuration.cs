using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    /// <summary>
    /// Allows configuration to be performed for the <see cref="EMS_SEEDCAPITAL_CONVERSIONS"/> entity type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}"/>
    /// <seealso cref="EntityTypeConfiguration{TEntityType}"/>
    internal sealed class EMS_SEEDCAPITAL_CONVERSIONS_Configuration : EntityTypeConfiguration<EMS_SEEDCAPITAL_CONVERSIONS>
    {
        /// <summary>
        /// The default name of the database table to which <see cref="EMS_SEEDCAPITAL_CONVERSIONS"/> entities will be mapped.
        /// </summary>
        public const string DefaultTableName = "EMS_SEEDCAPITAL_CONVERSIONS";

        /// <summary>
        /// Initializes a new instance of the <see cref="EMS_SEEDCAPITAL_CONVERSIONS_Configuration"/> class.
        /// </summary>
        /// <param name="tableName">An optional <see cref="string"/> that, if provided, specifies the name of
        /// the table that configured entities will map to. Default is <see cref="DefaultTableName"/>.</param>
        /// <inheritdoc/>
        public EMS_SEEDCAPITAL_CONVERSIONS_Configuration(string tableName = DefaultTableName)
        {
            // Table mapping
            ToTable(tableName);

            // Primary key mapping
            HasKey(c => c.Id);

            // Property mappings
            Property(c => c.AdditionalConversionCost).HasColumnName("ADDITIONALCONVERSIONCOST");
            Property(c => c.ApprovalDate).HasColumnName("APPROVALDATE").IsOptional();
            Property(c => c.CalculatedConversionShares).HasColumnName("CALCULATEDCONVERSIONSHARES").IsRequired();
            Property(c => c.CompanyId).HasColumnName("COMPANYID").IsRequired();
            Property(c => c.ConversionDate).HasColumnName("CONVERSIONDATE").IsRequired();
            Property(c => c.ConversionInterest).HasColumnName("CONVERSIONINTEREST").IsRequired();
            Property(c => c.ConversionResidual).HasColumnName("CONVERSIONRESIDUAL").IsRequired();
            Property(c => c.ConversionSecurityId).HasColumnName("CONVERSIONSECURITYID").IsRequired();
            Property(c => c.ConversionTransactionId).HasColumnName("CONVERSIONTRANSACTIONID").IsRequired();
            Property(c => c.CreatedDate).HasColumnName("CREATEDDATE").HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed);
            Property(c => c.DebtIdNumber).HasColumnName("DEBTIDNUMBER").HasMaxLength(100).IsRequired().IsUnicode(false);
            Property(c => c.DiscountPercentage).HasColumnName("DISCOUNTPERCENTAGE").HasPrecision(6, 4);
            Property(c => c.DiscountPurchasePrice).HasColumnName("DISCOUNTPURCHASEPRICE");
            Property(c => c.EquityHolderId).HasColumnName("EQUITYHOLDERID").IsRequired();
            Property(c => c.Id).HasColumnName("ID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(c => c.LastModifiedByRoleId).HasColumnName("LASTMODIFIEDROLEID").IsRequired();
            Property(c => c.LastModifiedByUserId).HasColumnName("LASTMODIFIEDUSERID").IsRequired();
            Property(c => c.PricePerShare).HasColumnName("PRICEPERSHARE").HasPrecision(18, 6);
            Property(c => c.Principal).HasColumnName("PRINCIPAL").IsRequired();
            Property(c => c.SeedCapitalId).HasColumnName("SEEDCAPITALID").IsRequired();
            Property(c => c.SeedCapitalIssuanceId).HasColumnName("SEEDCAPITALISSUANCEID").IsRequired();
            Property(c => c.TotalConversionAmount).HasColumnName("TOTALCONVERSIONAMOUNT").IsRequired();
            Property(c => c.TotalSharesConverted).HasColumnName("TOTALSHARESCONVERTED").IsRequired();
            Property(c => c.ConversionInterestOverridden).HasColumnName("CONVERSIONINTERESTOVERRIDDEN").IsUnicode().IsRequired();
            Property(c => c.RecordImported).HasColumnName("RECORDIMPORTED").IsUnicode().IsRequired().HasMaxLength(1);

            // Navigation properties
            HasRequired(c => c.Company).WithMany().HasForeignKey(c => c.CompanyId);
            HasRequired(c => c.ConversionSecurity).WithMany().HasForeignKey(c => c.ConversionSecurityId);
            HasRequired(c => c.ConversionTransaction).WithMany().HasForeignKey(c => c.ConversionTransactionId);
            HasRequired(c => c.EquityHolder).WithMany().HasForeignKey(c => c.EquityHolderId);
            HasRequired(c => c.SeedCapital).WithMany().HasForeignKey(c => c.SeedCapitalId);
            HasRequired(c => c.SeedCapitalIssuance).WithMany(e => e.EMS_SEEDCAPITAL_CONVERSIONS).HasForeignKey(c => c.SeedCapitalIssuanceId);
        }
    }
}