using System.Collections.Generic;

namespace EM.BusinessLogic.Reports
{
    public class ReportCategory
    {
        public int CatagoryId { get; set; }
        public string CatagoryName { get; set; }
        public List<ReportSubcategory> reportSubcategories { get; set; }
    }
}
