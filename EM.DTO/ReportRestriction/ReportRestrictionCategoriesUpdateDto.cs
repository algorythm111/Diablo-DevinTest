using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.ReportRestriction
{
    public class ReportRestrictionCategoriesUpdateDto
    {
        public decimal RestrictionId { get; set; }

        public bool IsCategory { get; set; }
        public bool IsCategorySelected { get; set; }

        public bool IsSubCategory { get; set; }
        public bool IsSubCategorySelected { get; set; }

        public decimal CategoryId { get; set; }
    }
}
