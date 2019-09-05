using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
   public class ReportDetailsDTO
    {
        public string ReportCode { get; set; }
        public string ReportName { get; set; }
        public string ReportTitle { get; set; }
        public int ReportCategory { get; set; }
        public int ReportSubCategory { get; set; }
        public List<ReportSubcategoryDTO> Category { get; set; }
        public List<ReportSubcategoryDTO> SubCategory { get; set; }
        public List<ReportColumnInformationDTO> AvailableColumns { get; set; }
        public List<ReportColumnInformationDTO> SortPriorityColumns { get; set; }
    }
}
