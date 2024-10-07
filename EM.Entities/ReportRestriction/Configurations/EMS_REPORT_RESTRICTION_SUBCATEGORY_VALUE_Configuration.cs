using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ReportRestriction.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE_Configuration : EntityTypeConfiguration<EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE>
    {
        private const string DefaultTableName = "EMS_REPORT_RESTRICTION_CATEGORY_VALUE";
        private const string Id = "ID";
        private const string ReportRestrictionCategoryValueId = "REPORTRESTRICTIONCATEGORYVALUEID";
        private const string SubcategoryId = "SUBCATEGORYID";
        private const string LastModUserId = "LASTMODUSERID";

        public EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE_Configuration(string tableName = DefaultTableName)
        {
            Property(e => e.ID)
                .HasColumnName(Id);

            Property(e => e.REPORTRESTRICTIONCATEGORYVALUEID)
                .HasColumnName(ReportRestrictionCategoryValueId);

            Property(e => e.SUBCATEGORYID)
                .HasColumnName(SubcategoryId);

            Property(e => e.LASTMODUSERID)
                .HasColumnName(LastModUserId);

            HasRequired(e => e.EMS_REPORT_RESTRICTION_CATEGORY_VALUE)
                .WithMany(e => e.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE)
                .HasForeignKey(e => e.REPORTRESTRICTIONCATEGORYVALUEID)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_REPORT_RESTRICTION_REPORT_VALUE)
                .WithRequired(e => e.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE)
                .HasForeignKey(e => e.SUBCATEGORYVALUEID)
                .WillCascadeOnDelete();
        }
    }
}
