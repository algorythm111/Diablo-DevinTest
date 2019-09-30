using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
    public class BatchReportEntryDTO : BaseDto
    {
        public int Id { get; set; }
        public int ReportBatchId { get; set; }
        public string ReportCode { get; set; }
        public string ReportName { get; set; }
        public int ReportProcessingOrder { get; set; }
        public bool CreateCSV { get; set; }
        public bool CreateCCSV { get; set; }
        public bool CreatePDF { get; set; }
        public bool CreateXLSX { get; set; }
        public bool CreateHTML { get; set; }
        public bool CreateTSV { get; set; }
        public string CSVFileName { get; set; }
        public string CCSVFileName { get; set; }
        public string PDFFileName { get; set; }
        public string XLSXFileName { get; set; }
        public string HTMLFileName { get; set; }
        public string TSVFileName { get; set; }

        public bool SummaryOnly { get; set; }
        public string PrintLayout { get; set; }
        public string PaperSize { get; set; }
        public ReportFilterGraphDTO Filters { get; set; }
        public ReportFilterGraphDTO SelectedFilters { get; set; }
    }
}
