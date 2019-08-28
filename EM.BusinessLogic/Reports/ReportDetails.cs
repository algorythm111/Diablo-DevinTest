using EM.BusinessLogic.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Reports
{
    public class ReportDetails
    {
        public int CompanyId { get; set; }
        public int Source { get; set; }
        public string ReportCode { get; set; }
        public string ReportName { get; set; }
        public string ReportTitle { get; set; }
        public int ReportCategory { get; set; }
        public int ReportSubCategory { get; set; }
        public List<ReportSubcategory> Category { get; set; }
        public List<ReportSubcategory> SubCategory { get; set; }
        public List<ReportColumnInformation> AvailableColumns { get; set; }
        public List<ReportColumnInformation> SortPriorityColumns { get; set; }

        public ReportDetails()
        {
            Category = new List<ReportSubcategory>();
            SubCategory = new List<ReportSubcategory>();
            AvailableColumns = new List<ReportColumnInformation>();
            SortPriorityColumns = new List<ReportColumnInformation>();
        }

    }
}
