using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Reports
{
    public class FormReportGraph
    {
        public string HeaderSection { get; set; }
        public List<FormReportData> FormReportDataList { get; set; }
        public string FooterSection { get; set; }

        public FormReportGraph()
        {
            FormReportDataList = new List<FormReportData>();
        }
    }
}
