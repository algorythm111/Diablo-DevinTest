using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Views.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="VEmsFxRate"/> type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}"/>
    public class VEmsFxRateConfiguration : EntityTypeConfiguration<VEmsFxRate>
    {
        private const string DefaultTableName = "V_EMS_FX_RATE";
        private const string FxRateId = "FXRATEID";
        private const string CompanyId = "COMPANYID";
        private const string AsOfDate = "ASOFDATE";
        private const string CurrencyCode = "CURRENCYCODE";
        private const string TargetCurrencyCode = "TARGETCURRENCYCODE";
        private const string OpenRate = "OPENRATE";
        private const string CloseRate = "CLOSERATE";
        private const string HighRate = "HIGHRATE";
        private const string LowRate = "LOWRATE";
        private const string AverageRate = "AVERAGERATE";
        private const string SpecialRate = "SPECIALRATE";
        //private const string DefaultRate = "DEFAULTRATE";
        private const string IsOverrideRate = "ISOVERRIDERATE";
        public VEmsFxRateConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName).HasKey(r => new { r.CompanyId, r.AsOfDate, r.CurrencyCode, r.TargetCurrencyCode });

            //Property Mappings
            Property(v => v.FxRateId).HasColumnName(FxRateId).HasPrecision(38, 0).IsRequired();
            Property(v => v.CompanyId).HasColumnName(CompanyId).HasPrecision(38, 0).IsRequired();
            Property(v => v.AsOfDate).HasColumnName(AsOfDate).IsRequired();
            Property(v => v.CurrencyCode).HasColumnName(CurrencyCode).HasMaxLength(3).IsUnicode(false).IsRequired();
            Property(v => v.TargetCurrencyCode).HasColumnName(TargetCurrencyCode).HasMaxLength(3).IsUnicode(false).IsRequired();
            Property(v => v.OpenRate).HasColumnName(OpenRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.CloseRate).HasColumnName(CloseRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.HighRate).HasColumnName(HighRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.LowRate).HasColumnName(LowRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.AverageRate).HasColumnName(AverageRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.SpecialRate).HasColumnName(SpecialRate).HasPrecision(38, 0).IsOptional();
            //Property(v => v.DefaultRate).HasColumnName(DefaultRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.IsOverrideRate).HasColumnName(IsOverrideRate).IsFixedLength().HasMaxLength(1).IsRequired();
        }
    }
}
