using System.Collections.Generic;

namespace EM.DTO.Reports
{
    //Added by Shravan 7-Oct-2018
    //To pass json data to the web page for rendering interactive report
    public class InteractiveReportDTO
    {
        public string ReportCode { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string CsvFileName { get; set; }
        public string CcsvFileName { get; set; }
        public string PdfFileName { get; set; }
        public string TxtFileName { get; set; }
        public string ReportFromDate { get; set; }
        public string ReportToDate { get; set; }
        public bool StandardReport { get; set; }
        public int Role { get; set; }
        public string InteractiveData { get; set; }
    }
}
