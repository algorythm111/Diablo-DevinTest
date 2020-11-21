using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    internal sealed class EMS_PROPOSED_SEEDCAPITAL_Configuration : EntityTypeConfiguration<EMS_PROPOSED_SEEDCAPITAL>
    {
        public EMS_PROPOSED_SEEDCAPITAL_Configuration()
        {
            // Table and key mappings
            ToTable("EMS_PROPOSED_SEEDCAPITAL").HasKey(s => s.Id);

            // Property Mappings
            Property(s => s.AccrualDays)
                .HasColumnName("ACCRUALDAYS")
                .HasMaxLength(10)
                .IsUnicode(false);

            Property(s => s.AdditionalConversionCost)
                .HasColumnName("ADDITIONALCONVERSIONCOST")
                .HasPrecision(10, 4);

            Property(s => s.BoardApprovalDate)
                .HasColumnName("BOARDAPPROVALDATE")
                .IsRequired();

            Property(s => s.CompanyId)
                .HasColumnName("COMPANYID")
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.ConversionPrice)
                .HasColumnName("CONVERSIONPRICE")
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.ConversionSecurityId)
                .HasColumnName("CONVERSIONSECURITYID")
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.ConvertAccruedInterest)
                .HasColumnName("CONVERTACCRUEDINTEREST")
                .HasMaxLength(1)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(s => s.DebtMaturityDate)
                .HasColumnName("DEBTMATURITYDATE")
                .IsOptional();

            Property(s => s.DiscountPercentage)
                .HasColumnName("DISCOUNTPERCENTAGE");

            Property(s => s.FractionalSharePayoutMethod)
                .HasColumnName("FRACTIONALSHAREPAYOUTMETHOD")
                .HasMaxLength(15)
                .IsUnicode(false);

            Property(s => s.Id)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.InterestCalculationFrequency)
                .HasColumnName("INTERESTCALCULATIONFREQUENCY")
                .HasMaxLength(25)
                .IsUnicode(false);

            Property(s => s.InterestCompounding)
                .HasColumnName("INTERESTCOMPOUNDING")
                .HasMaxLength(1)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(s => s.InterestRate)
                .HasColumnName("INTERESTRATE")
                .HasPrecision(6, 4)
                .IsOptional();

            Property(s => s.InterestRateVariesOverTime)
                .HasColumnName("INTERESTRATEVARIES")
                .HasMaxLength(1)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(s => s.InterestPaymentMethod)
                .HasColumnName("INTERESTPAYMENTMETHOD")
                .HasMaxLength(25)
                .IsUnicode(false);

            Property(s => s.LastModfiedCompanyId)
                .HasColumnName("LASTMODCOMPANYID")
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.LastModifiedDateTime)
                .HasColumnName("LASTMODDATETIME")
                .IsOptional();

            Property(s => s.LastModifiedRoleId)
                .HasColumnName("LASTMODROLEID")
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.LastModifiedSalesRepId)
                .HasColumnName("LASTMODEMPSALESREPID")
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.LastModifiedUserId)
                .HasColumnName("LASTMODUSERID")
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.MaxAuthorizedPrincipal)
                .HasColumnName("MAXAUTHORIZEDPRINCIPAL")
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.PostMoneyValuation)
                .HasColumnName("POSTMONEYVALUATION")
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.PreMoneyValuation)
                .HasColumnName("PREMONEYVALUATION")
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.SecurityName)
                .HasColumnName("SECURITYNAME")
                .HasMaxLength(50)
                .IsRequired()
                .IsUnicode(false);

            Property(s => s.SecurityTypeId)
                .HasColumnName("SECURITYTYPELOOKUPID")
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.SeedCapitalStartingNumber)
                .HasColumnName("SEEDCAPITALSTARTNUMBER")
                .IsRequired();

            Property(s => s.SequenceNumber)
                .HasColumnName("SEQUENCENUM")
                .HasPrecision(38, 0)
                /*.HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed)*/;

            Property(s => s.ValuationCap)
                .HasColumnName("VALUATIONCAP")
                .HasPrecision(38, 0);

            // Navigation Properties
            //HasMany(s => s.SeedCapitalConversions)
            //    .WithRequired(c => c.SeedCapital)
            //    .HasForeignKey(c => c.SeedCapitalId);

            //HasMany(s => s.SeedCapitalIssuances)
            //    .WithRequired(i => i.EmsSeedCapital)
            //    .HasForeignKey(i => i.SEEDCAPITALID);

            HasRequired(s => s.ConversionSecurity)
                .WithMany()
                .HasForeignKey(s => s.ConversionSecurityId);

            //HasMany(s => s.InterestRates)
            //    .WithRequired(r => r.SeedCapital)
            //    .HasForeignKey(r => r.SecurityId);

            HasRequired(s => s.SecurityType)
                .WithMany()
                .HasForeignKey(s => s.SecurityTypeId);

            HasMany(e => e.EMS_OUTCOME_SCENARIO_LINK)
                .WithRequired(e => e.EMS_PROPOSED_SEEDCAPITAL)
                .HasForeignKey(e => e.PROPOSEDSEEDCAPITALID)
                .WillCascadeOnDelete();
        }
    }
}
