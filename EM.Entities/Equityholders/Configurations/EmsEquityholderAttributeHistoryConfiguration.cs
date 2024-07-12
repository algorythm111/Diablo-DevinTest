using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsEquityholderAttributeHistoryConfiguration : EntityTypeConfiguration<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY>
    {
        private const string DefaultTableName = "EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY";
        private const string Id = "ID";
        private const string AttributeMappingId = "EQUITYHOLDEREQUITYHOLDERATTRIBUTEMAPPINGID";
        private const string AttributeValue = "EQUITYHOLDERATTRIBUTEVALUE";
        private const string AsOfDate = "ASOFDATE";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";

        private const string UniqueConstraintName = "EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY_MAPPING_VALUE_ASOFDATE_UK";
        public EmsEquityholderAttributeHistoryConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.ID)
                .HasIndex(u => new { u.EQUITYHOLDERATTRIBUTEMAPPINGID, u.EQUITYHOLDERATTRIBUTEVALUE, u.ASOFDATE })
                .IsUnique().HasName(UniqueConstraintName);

            //Property Mappings
            Property(e => e.ID)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.EQUITYHOLDERATTRIBUTEMAPPINGID)
                .HasColumnName(AttributeMappingId)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.EQUITYHOLDERATTRIBUTEVALUE)
                .HasColumnName(AttributeValue)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.ASOFDATE)
                .HasColumnName(AsOfDate)
               .IsRequired();

            Ignore(i => i.SOURCE);

            Property(v => v.LASTMODDATETIME)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            Property(v => v.LASTMODUSERID)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);

            HasRequired(e => e.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING)
                .WithMany()
                .HasForeignKey(e => e.EQUITYHOLDERATTRIBUTEMAPPINGID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LASTMODUSERID)
                .WillCascadeOnDelete(false);
        }
    }
}
