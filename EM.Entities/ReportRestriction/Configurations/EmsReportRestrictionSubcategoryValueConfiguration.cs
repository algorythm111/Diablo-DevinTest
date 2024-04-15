using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ReportRestriction.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EmsReportRestrictionSubcategoryValueConfiguration : EntityTypeConfiguration<EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE>
    {
        private const string DefaultTableName = "EMS_REPORT_RESTRICTION_CATEGORY_VALUE";
        private const string Id = "ID";
        private const string ReportRestrictionCategoryValueId = "REPORTRESTRICTIONCATEGORYVALUEID";
        private const string SubcategoryId = "SUBCATEGORYID";
        private const string LastModUserId = "LASTMODUSERID";

        public EmsReportRestrictionSubcategoryValueConfiguration(string tableName = DefaultTableName)
        {
            Property(e => e.ID)
                .HasColumnName(Id)
                .HasPrecision(38, 0);

            Property(e => e.REPORTRESTRICTIONCATEGORYVALUEID)
                .HasColumnName(ReportRestrictionCategoryValueId)
                .HasPrecision(38, 0);

            Property(e => e.SUBCATEGORYID)
                .HasColumnName(SubcategoryId)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);


        }
    }
}
