using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ReportRestriction.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_REPORT_RESTRICTION_ENTITY"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EMS_REPORT_RESTRICTION_ENTITY_Configuration : EntityTypeConfiguration<EMS_REPORT_RESTRICTION_ENTITY>
    {
        private const string DefaultTableName = "EMS_REPORT_RESTRICTION_ENTITY";
        private const string RestrictionId = "RESTRICTIONID";
        private const string RestrictionName = "RESTRICTIONNAME";
        private const string CompanyId = "COMPANYID";
        private const string IsDeleted = "ISDELETED";
        private const string LastModUserId = "LASTMODUSERID";

        public EMS_REPORT_RESTRICTION_ENTITY_Configuration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.RESTRICTIONID);

            // property mapping
            Property(e => e.RESTRICTIONID)
                .HasColumnName(RestrictionId)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.RESTRICTIONNAME)
                .HasColumnName(RestrictionName)
                .IsUnicode(false)
                .IsRequired();

            Property(e => e.COMPANYID)
                .HasColumnName(CompanyId);

            Property(e => e.ISDELETED)
                .HasColumnName(IsDeleted)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(e => e.LASTMODUSERID)
                .HasColumnName(LastModUserId);

            HasMany(e => e.EMS_REPORT_RESTRICTION_USER_MAPPING)
                .WithRequired(e => e.EMS_REPORT_RESTRICTION_ENTITY)
                .HasForeignKey(k => k.RESTRICTIONID);

            HasMany(e => e.EMS_REPORT_RESTRICTION_CATEGORY_VALUE)
                .WithRequired(e => e.EMS_REPORT_RESTRICTION_ENTITY)
                .HasForeignKey(e => e.RESTRICTIONID)
                .WillCascadeOnDelete();
        }
    }
}
