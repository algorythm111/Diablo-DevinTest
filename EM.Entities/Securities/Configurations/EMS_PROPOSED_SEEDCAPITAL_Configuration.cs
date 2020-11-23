using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    internal sealed class EMS_PROPOSED_SEEDCAPITAL_Configuration : EntityTypeConfiguration<EMS_PROPOSED_SEEDCAPITAL>
    {
        public EMS_PROPOSED_SEEDCAPITAL_Configuration()
        {
            // Property Mappings
            Property(s => s.ACCRUALDAYS)
                .HasMaxLength(10)
                .IsUnicode(false);

            Property(s => s.ADDITIONALCONVERSIONCOST)
                .HasPrecision(10, 4);

            Property(s => s.BOARDAPPROVALDATE)
                .IsRequired();

            Property(s => s.COMPANYID)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.CONVERSIONPRICE)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.CONVERSIONSECURITYID)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.CONVERTACCRUEDINTEREST)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(s => s.DEBTMATURITYDATE)
                .IsOptional();

            Property(s => s.DISCOUNTPERCENTAGE)
                .IsOptional();

            Property(s => s.FRACTIONALSHAREPAYOUTMETHOD)
                .HasMaxLength(15)
                .IsUnicode(false);

            Property(s => s.ID)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.INTERESTCALCULATIONFREQUENCY)
                .HasMaxLength(25)
                .IsUnicode(false);

            Property(s => s.INTERESTCOMPOUNDING)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(s => s.INTERESTRATE)
                .HasPrecision(6, 4)
                .IsOptional();

            Property(s => s.INTERESTRATEVARIES)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(s => s.INTERESTPAYMENTMETHOD)
                .HasMaxLength(25)
                .IsUnicode(false);

            Property(s => s.LASTMODCOMPANYID)
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.LASTMODDATETIME)
                .IsOptional();

            Property(s => s.LASTMODROLEID)
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.LASTMODUSERID)
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.MAXAUTHORIZEDPRINCIPAL)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.POSTMONEYVALUATION)
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.PREMONEYVALUATION)
                .HasPrecision(38, 0)
                .IsOptional();

            Property(s => s.SECURITYNAME)
                .HasMaxLength(50)
                .IsRequired()
                .IsUnicode(false);

            Property(s => s.SECURITYTYPELOOKUPID)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(s => s.SEEDCAPITALSTARTNUMBER)
                .IsRequired();

            Property(s => s.SEQUENCENUM)
                .HasPrecision(38, 0);

            Property(s => s.VALUATIONCAP)
                .HasPrecision(38, 0);

            // Navigation Properties

            HasRequired(s => s.ConversionSecurity)
                .WithMany()
                .HasForeignKey(s => s.CONVERSIONSECURITYID);

            HasRequired(s => s.SecurityType)
                .WithMany()
                .HasForeignKey(s => s.SECURITYTYPELOOKUPID);

            //HasMany(s => s.SeedCapitalConversions)
            //    .WithRequired(c => c.SeedCapital)
            //    .HasForeignKey(c => c.SeedCapitalId);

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
