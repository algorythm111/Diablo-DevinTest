using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Reports
{
    public class FormReportFilter
    {
        public int FormId { get; set; }
        public string FormReportName { get; set; }
        public string PageTitle { get; set; }
        public DateTime? ExerciseFromDate { get; set; }
        public DateTime? ExerciseToDate { get; set; }
        public List<int> EquityHolderIds { get; set; }
        public List<string> Countries { get; set; }
        public List<ReportFilterItem> ReportFilterItems { get; set; }

        public FormReportFilter()
        {
            EquityHolderIds = new List<int>();
            Countries = new List<string>();
            ReportFilterItems = new List<ReportFilterItem>();
        }
    }
}
