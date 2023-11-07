using EM.Entities.FxRates;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Features.Configurations
{
    public class EmsFxRateOverrideConfiguration : EntityTypeConfiguration<EmsFxRateOverride>
    {
        public EmsFxRateOverrideConfiguration()
        {
            Property(e => e.FxRateOverrideId)
                .HasColumnName("FXRATEOVERRIDEID");
            Property(e => e.CompanyId)
                .HasColumnName("COMPANYID");
            Property(e => e.AsOfDate)
                .HasColumnName("ASOFDATE");
            Property(e => e.CurrencyCode)
                .HasColumnName("CURRENCYCODE");
            Property(e => e.TargetCurrencyCode)
                .HasColumnName("TARGETCURRENCYCODE");
            Property(e => e.OpenRate)
                .HasColumnName("OPENRATE");
            Property(e => e.CloseRate)
                .HasColumnName("CLOSERATE");
            Property(e => e.HighRate)
                .HasColumnName("HIGHRATE");
            Property(e => e.LowRate)
                .HasColumnName("LOWRATE");
            Property(e => e.AverageRate)
                .HasColumnName("AVERAGERATE");
            Property(e => e.SpecialRate)
                .HasColumnName("SPECIALRATE");
            Property(e => e.Remark)
                .HasColumnName("REMARK");
            Property(e => e.LastModDateTime)
                .HasColumnName("LASTMODDATETIME");
            Property(e => e.LastModUserId)
                .HasColumnName("LASTMODUSERID");
            Property(e => e.LastModRoleId)
                .HasColumnName("LASTMODROLEID");
        }
    }
}
