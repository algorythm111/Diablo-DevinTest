using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Reports
{
    public class BatchReportQueueEntry
    {
        public int JobId { get; set; }
        public string JobBRSID { get; set; }
        public decimal CompanyId { get; set; }
        public string CompanyName { get; set; }
        public DateTime DateTimeReportSubmitted { get; set; }
        public DateTime? DateTimeReportStarted { get; set; }
        public string Requestor { get; set; }
        public string Priority { get; set; }
        public decimal JobType { get; set; }
        public string ReportName { get; set; }
        public string ReportDateRange { get; set; }
        public string ReportFromDate { get; set; }
        public string ReportToDate { get; set; }
        public string TotalRunTime { get; set; }
        public string MonthQuarter { get; set; }
        public string JobStatus { get; set; }
        public string ErrorFlag { get; set; }
        public string JobStatusDescr { get; set; }
        public int SortOrder { get; set; }
        public string PdfFileName { get; set; }
        public string CsvFileName { get; set; }
        public string CcsvFileName { get; set; }
        public bool IncludeCsv { get; set; }
        public bool IncludeCcsv { get; set; }
        public bool IncludePdf { get; set; }
        public bool IncludeHTML { get; set; }
        public bool IncludeXLSX { get; set; }
        public bool IncludeXXLSX { get; set; }
        public bool IncludeTSV { get; set; }
        public string DestinationFolder { get; set; }
        public bool PDFExists { get; set; }
        public bool CSVExists { get; set; }
        public bool CCSVExists { get; set; }
        public bool HTMLExists { get; set; }
        public bool XLSExists { get; set; }
        public bool XXLSExists { get; set; }
        public bool TXTExists { get; set; }
        public bool IncludeCsvZip { get; set; }
        public bool CSVZipExists { get; set; }
        public bool IncludeCcsvZip { get; set; }
        public bool CCSVZipExists { get; set; }
        public bool IncludeTSVZip { get; set; }
        public bool TXTZipExists { get; set; }
        //Added as part of CEM-28833 - View on Run time and Number of Records (1020) to get the count of records processed.
        public string RecordsProcessed { get; set; }
    }
}
