using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.FxRates.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_FXRATE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EMS_FXRATE_Configuration : EntityTypeConfiguration<EMS_FXRATE>
    {
        private const string DefaultTableName = "EMS_FXRATE";
        public EMS_FXRATE_Configuration(string tableName = DefaultTableName)
        {
            //Property mapping - table and key
            ToTable(tableName).HasKey(k => k.FXRATEID);

            //Property Mappings - Mandatory
            Property(e => e.FXRATEID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity).HasPrecision(38, 0).IsRequired();
            Property(e => e.CREATEDATE).IsRequired();
            Property(e => e.ASOFDATE).IsRequired();
            Property(e => e.CURRENCYCODE).IsUnicode(false).HasMaxLength(3).IsFixedLength().IsRequired();
            Property(e => e.TARGETCURRENCYCODE).IsUnicode(false).HasMaxLength(3).IsFixedLength().IsRequired();
            Property(e => e.OPENRATE).HasPrecision(38, 0).IsRequired();
            Property(e => e.CLOSERATE).HasPrecision(38, 0).IsRequired();
            Property(e => e.HIGHRATE).IsRequired();
            Property(e => e.LOWRATE).HasPrecision(38, 0).HasPrecision(38, 0).IsRequired();
            Property(e => e.PROVIDER).HasColumnName("PROVIDER").HasPrecision(38, 0).IsRequired();

            //Property Mappings - Mandatory
            Property(e => e.STARTDATE);
            Property(e => e.ENDDATE);

        }
    }
}
