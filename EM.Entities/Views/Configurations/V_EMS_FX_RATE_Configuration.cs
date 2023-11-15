using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Views.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="V_EMS_FX_RATE"/> type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}"/>
    public class V_EMS_FX_RATE_Configuration : EntityTypeConfiguration<V_EMS_FX_RATE>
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
        public V_EMS_FX_RATE_Configuration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName).HasKey(r => new { r.COMPANYID, r.ASOFDATE, r.CURRENCYCODE, r.TARGETCURRENCYCODE });

            //Property Mappings
            Property(v => v.FXRATEID).HasColumnName(FxRateId).HasPrecision(38, 0).IsRequired();
            Property(v => v.COMPANYID).HasColumnName(CompanyId).HasPrecision(38, 0).IsRequired();
            Property(v => v.ASOFDATE).HasColumnName(AsOfDate).IsRequired();
            Property(v => v.CURRENCYCODE).HasColumnName(CurrencyCode).HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
            Property(v => v.TARGETCURRENCYCODE).HasColumnName(TargetCurrencyCode).HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
            Property(v => v.OPENRATE).HasColumnName(OpenRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.CLOSERATE).HasColumnName(CloseRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.HIGHRATE).HasColumnName(HighRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.LOWRATE).HasColumnName(LowRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.AVERAGERATE).HasColumnName(AverageRate).HasPrecision(38, 0).IsRequired();
            Property(v => v.SPECIALRATE).HasColumnName(SpecialRate).HasPrecision(38, 0).IsOptional();
            Property(v => v.ISOVERRIDERATE).HasColumnName(IsOverrideRate).IsFixedLength().HasMaxLength(1).IsRequired();
        }
    }
}
