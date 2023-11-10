using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FxRates.Configurations
{
    public class EmsFxRateConfiguration : EntityTypeConfiguration<EmsFxRate>
    {
        public EmsFxRateConfiguration()
        {
            ToTable("EMS_FXRATE");
            HasKey(k => k.FxRateId);

            #region Mandatory Field

            Property(e => e.FxRateId)
                .HasColumnName("FXRATEID")
                .HasPrecision(38, 0)
                .IsRequired();
            Property(e => e.CreateDate)
                .HasColumnName("CREATEDATE")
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
            Property(e => e.OpenRate)
                .HasColumnName("OPENRATE")
                .HasPrecision(38, 0)
                .IsRequired();
            Property(e => e.CloseRate)
                .HasColumnName("CLOSERATE")
                .HasPrecision(38, 0)
                .IsRequired();
            Property(e => e.HighRate)
                .HasColumnName("HIGHRATE")
                .IsRequired();
            Property(e => e.LowRate)
                .HasColumnName("LOWRATE")
                .HasPrecision(38, 0)
                .IsRequired();
            Property(e => e.AverageRate)
                .HasColumnName("AVERAGERATE")
                .HasPrecision(38, 0)
                .IsRequired();
            Property(e => e.Provider)
                .HasColumnName("PROVIDER")
                .HasPrecision(38, 0)
                .IsRequired();

            #endregion

            #region Optional Field

            Property(e => e.StartDate)
                .HasColumnName("STARTDATE");
            Property(e => e.EndDate)
                .HasColumnName("ENDDATE");

            #endregion
        }
    }
}
