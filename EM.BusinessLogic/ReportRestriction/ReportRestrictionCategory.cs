using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ReportRestriction
{
    public class ReportRestrictionCategory
    {
        public decimal CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string IsSelected { get; set; }
        public string ReportCode { get; set; }
        public string IncludeAllSubCategories { get; set; }
        public IList<ReportRestrictionCategory> SubCategories { get; set; }
        public decimal ParentId { get; set; }
        public string IncludeAllReports { get; set; }
    }
}
