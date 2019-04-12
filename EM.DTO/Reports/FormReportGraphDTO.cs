using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
    public class FormReportGraphDTO
    {
        public string HeaderSection { get; set; }
        public List<FormReportDataDTO> FormReportDataList { get; set; }
        public string FooterSection { get; set; }
    }
}
