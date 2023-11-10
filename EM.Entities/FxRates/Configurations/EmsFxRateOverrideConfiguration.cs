using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.FxRates.Configurations
{
    public class EmsFxRateOverrideConfiguration : EntityTypeConfiguration<EmsFxRateOverride>
    {
        public EmsFxRateOverrideConfiguration()
        {
            ToTable("EMS_FXRATE_OVERRIDE");
            HasKey(k => k.FxRateOverrideId);

            #region Mandatory Field

            Property(e => e.FxRateOverrideId)
                .HasColumnName("FXRATEOVERRIDEID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();
            Property(e => e.CompanyId)
                .HasColumnName("COMPANYID")
                .HasPrecision(38, 0)
                .IsRequired();
            Property(e => e.AsOfDate)
                .HasColumnName("ASOFDATE")
                .IsRequired();
            Property(e => e.CurrencyCode)
                .HasColumnName("CURRENCYCODE")
                .IsUnicode(false)
                .HasMaxLength(3)
                .IsRequired();
            Property(e => e.TargetCurrencyCode)
                .HasColumnName("TARGETCURRENCYCODE")
                .IsUnicode(false)
                .HasMaxLength(3)
                .IsRequired();

            #endregion

            #region Optional Fields

            Property(e => e.OpenRate)
                .HasColumnName("OPENRATE")
                .HasPrecision(38, 0);
            Property(e => e.CloseRate)
                .HasColumnName("CLOSERATE")
                .HasPrecision(38, 0);
            Property(e => e.HighRate)
                .HasColumnName("HIGHRATE");
            Property(e => e.LowRate)
                .HasColumnName("LOWRATE")
                .HasPrecision(38, 0);
            Property(e => e.AverageRate)
                .HasColumnName("AVERAGERATE")
                .HasPrecision(38, 0);
            Property(e => e.SpecialRate)
                .HasColumnName("SPECIALRATE")
                .HasPrecision(38, 0);
            Property(e => e.Remark)
                .HasColumnName("REMARK")
                .IsUnicode(false)
                .HasMaxLength(40);
            Property(e => e.LastModDateTime)
                .HasColumnName("LASTMODDATETIME");
            Property(e => e.LastModUserId)
                .HasColumnName("LASTMODUSERID")
                .HasPrecision(38, 0);
            Property(e => e.LastModRoleId)
                .HasColumnName("LASTMODROLEID")
                .HasPrecision(38, 0);

            #endregion

            #region Keys

            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .WillCascadeOnDelete();

            #endregion
        }
    }
}
