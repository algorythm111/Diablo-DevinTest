using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Core.Objects.DataClasses;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ReportRestriction.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_REPORT_RESTRICTION_CATEGORY_VALUE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsReportRestrictionCategoryValueConfiguration : EntityTypeConfiguration<EMS_REPORT_RESTRICTION_CATEGORY_VALUE>
    {
        private const string DefaultTableName = "EMS_REPORT_RESTRICTION_CATEGORY_VALUE";
        private const string Id = "ID";
        private const string RestrictionId = "RESTRICTIONID";
        private const string CategoryId = "CATEGORYID";
        private const string IncludeAllSubcategories = "INCLUDEALLSUBCATEGORIES";
        private const string LastModUserId = "LASTMODUSERID";
        public EmsReportRestrictionCategoryValueConfiguration(string tableName = DefaultTableName)
        {
            Property(e => e.ID)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .HasPrecision(38, 0);

            Property(e => e.RESTRICTIONID)
                .HasColumnName(RestrictionId)
                .HasPrecision(38, 0);
            
            Property(e => e.CATEGORYID)
                .HasColumnName(CategoryId)
                .HasPrecision(38, 0);

            Property(e => e.INCLUDEALLSUBCATEGORIES)
                .HasColumnName(IncludeAllSubcategories)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE)
                .WithRequired(e => e.EMS_REPORT_RESTRICTION_CATEGORY_VALUE)
                .HasForeignKey(e => e.REPORTRESTRICTIONCATEGORYVALUEID);

        }
    }
}
