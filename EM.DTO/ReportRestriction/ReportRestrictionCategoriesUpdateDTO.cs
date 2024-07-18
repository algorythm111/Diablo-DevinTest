using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.ReportRestriction
{
    public class ReportRestrictionCategoriesUpdateDTO
    {
        public decimal RestrictionId { get; set; }

        public bool IsCategory { get; set; }
        public bool IsCategorySelected { get; set; }

        public bool IsSubCategory { get; set; }
        public bool IsSubCategorySelected { get; set; }
        public bool IncludeAllSubCategories { get; set; }
        public bool IncludeAllReports { get; set; }

        public decimal CategoryId { get; set; }
        public decimal SubCategoryId { get; set; }

        public string ReportCode { get; set; }
        public bool IsReportSelected { get; set; }
    }
}
