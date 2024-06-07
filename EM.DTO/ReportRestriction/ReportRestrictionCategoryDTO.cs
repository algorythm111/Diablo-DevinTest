using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.ReportRestriction
{
    public class ReportRestrictionCategoryDTO
    {
        public decimal CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string IsSelected { get; set; }
        public string ReportCode { get; set; }
        public string IncludeAllSubCategories { get; set; }
        public int ParentId { get; set; }
        public IList<ReportRestrictionCategoryDTO> SubCategories { get; set; }
        public string IncludeAllReports { get; set; }
    }
}
