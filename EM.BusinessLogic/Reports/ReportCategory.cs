using System.Collections.Generic;

namespace EM.BusinessLogic.Reports
{
    public class ReportCategory
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<ReportSubcategory> ReportSubcategories { get; set; }
    }
}
