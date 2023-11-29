using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.FxRates.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_FXRATE_OVERRIDE"/> type.
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EMS_FXRATE_OVERRIDE_Configuration : EntityTypeConfiguration<EMS_FXRATE_OVERRIDE>
    {
        private const string DefaultTableName = "EMS_FXRATE_OVERRIDE";
        public EMS_FXRATE_OVERRIDE_Configuration(string tableName = DefaultTableName)
        {
            //Property mapping - table and key
            ToTable(tableName).HasKey(k => k.FXRATEOVERRIDEID);
            
            //Property Mappings - Mandatory
            Property(e => e.FXRATEOVERRIDEID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity).HasPrecision(38, 0).IsRequired();
            Property(e => e.COMPANYID).HasPrecision(38, 0).IsRequired();
            Property(e => e.ASOFDATE).IsRequired();
            Property(e => e.CURRENCYCODE).IsUnicode(false).HasMaxLength(3).IsFixedLength().IsRequired();
            Property(e => e.TARGETCURRENCYCODE).IsUnicode(false).HasMaxLength(3).IsFixedLength().IsRequired();

            //Property Mappings - optional
            Property(e => e.OPENRATE).HasPrecision(38, 0);
            Property(e => e.CLOSERATE).HasPrecision(38, 0);
            Property(e => e.HIGHRATE).HasPrecision(38, 0);
            Property(e => e.LOWRATE).HasPrecision(38, 0);
            Property(e => e.HIGHRATE).HasPrecision(38, 0);
            Property(e => e.CLOSERATE).HasPrecision(38, 0);
            Property(e => e.OPENRATE).HasPrecision(38, 0);
            Property(e => e.AVERAGERATE).HasPrecision(38, 0);
            Property(e => e.SPECIALRATE).HasPrecision(38, 0);
            Property(e => e.REMARK).IsUnicode(false).HasMaxLength(40);
            Property(e => e.LASTMODDATETIME);
            Property(e => e.LASTMODUSERID);
            Property(e => e.LASTMODROLEID);

            //Property Mappings - Navigational property
            HasRequired(e => e.BS__EMS_COMPANY).WithMany().HasForeignKey(e => e.COMPANYID).WillCascadeOnDelete();

        }
    }
}