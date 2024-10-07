using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ReportRestriction.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_REPORT_RESTRICTION_CATEGORY_VALUE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EMS_REPORT_RESTRICTION_CATEGORY_VALUE_Configuration : EntityTypeConfiguration<EMS_REPORT_RESTRICTION_CATEGORY_VALUE>
    {
        private const string DefaultTableName = "EMS_REPORT_RESTRICTION_CATEGORY_VALUE";
        private const string Id = "ID";
        private const string RestrictionId = "RESTRICTIONID";
        private const string CategoryId = "CATEGORYID";
        private const string IncludeAllSubcategories = "INCLUDEALLSUBCATEGORIES";
        private const string LastModUserId = "LASTMODUSERID";
        public EMS_REPORT_RESTRICTION_CATEGORY_VALUE_Configuration(string tableName = DefaultTableName)
        {
            Property(e => e.ID)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(e => e.RESTRICTIONID)
                .HasColumnName(RestrictionId);

            Property(e => e.CATEGORYID)
                .HasColumnName(CategoryId);

            Property(e => e.INCLUDEALLSUBCATEGORIES)
                .HasColumnName(IncludeAllSubcategories)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasColumnName(LastModUserId);

            HasMany(e => e.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE)
                .WithRequired(e => e.EMS_REPORT_RESTRICTION_CATEGORY_VALUE)
                .HasForeignKey(e => e.REPORTRESTRICTIONCATEGORYVALUEID)
                .WillCascadeOnDelete();

            HasRequired(e => e.EMS_REPORT_RESTRICTION_ENTITY)
                .WithMany(e => e.EMS_REPORT_RESTRICTION_CATEGORY_VALUE)
                .HasForeignKey(e => e.RESTRICTIONID)
                .WillCascadeOnDelete();

            HasRequired(e => e.LOGI_EMS_REPORT_CATEGORY)
                .WithMany(e => e.EMS_REPORT_RESTRICTION_CATEGORY_VALUE)
                .HasForeignKey(e => e.CATEGORYID);
        }
    }
}
