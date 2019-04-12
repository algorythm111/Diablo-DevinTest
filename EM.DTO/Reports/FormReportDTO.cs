using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
    public class FormReportDTO
    {
        public string ReportCode { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string CurrencySymbol { get; set; }
        public DateTime ExerciseFromDate { get; set; }
        public DateTime ExerciseToDate { get; set; }
        public bool IsSOA { get; set; }
        public bool IsESPP { get; set; }
        public List<FormReportGraphDTO> FormReportGraphs { get; set; }
    }
}
