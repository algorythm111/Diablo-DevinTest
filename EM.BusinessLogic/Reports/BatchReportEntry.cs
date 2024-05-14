using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Reports.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Reports
{
    public class BatchReportEntry : BaseEntity
    {
        public BatchReportEntry()
        {

        }

        public BatchReportEntry(Report report)
        {
            ReportCode = report.ReportCode;
            ReportName = report.Name;
            ReportProcessingOrder = report.ProcessingOrder;
            CreateCSV = report.IsCsv;
            CreateCCSV = report.IsCcsv;
            CreatePDF = report.IsPdf;
            CreateHTML = report.IsHtml;
            CreateXLSX = report.IsXlsx;
            CreateXXLSX = report.IsXXlsx;
            CreateTSV = report.IsTsv;
            CreateCSVZip = report.IsCsvZip;
            CreateCCSVZip = report.IsCcsvZip;
            CreateTSVZip = report.IsTsvZip;
            PDFFileName = report.PdfFileName;
            CSVFileName = report.CsvFileName;
            CCSVFileName = report.CcsvFileName;
            HTMLFileName = report.HtmlFileName;
            XLSXFileName = report.XlsxFileName;
            XXLSXFileName = report.XXlsxFileName;
            TSVFileName = report.TsvFileName;
            CSVZipFileName = report.CsvZipFileName;
            CCSVZipFileName = report.CcsvZipFileName;
            TSVZipFileName = report.TsvZipFileName;
            SummaryOnly = report.IsSummary;
            UserId = report.UserId;
            RoleId = (int)report.Role;
            ReportFromDate = report.ReportFromDate;
            ReportToDate = report.ReportToDate;
            ExcludeReportParameters = report.ExcludeReportParameters;
        }

        public int ReportBatchId { get; set; }
        public string ReportCode { get; set; }
        public string ReportName { get; set; }
        public string ReportFromDate { get; set; }
        public string ReportToDate { get; set; }
        public int ReportProcessingOrder { get; set; }
        public bool IsBIRTReport { get; set; }
        public bool CreateCSV { get; set; }
        public bool CreateCCSV { get; set; }
        public bool CreatePDF { get; set; }

        //Below 3 properties (CreateHTML,CreateXLSX,CreateTSV) added by Shravan 7-Dec-18
        public bool CreateHTML { get; set; }
        public bool CreateXLSX { get; set; }
        public bool CreateXXLSX { get; set; }
        public bool CreateTSV { get; set; }
        public bool CreateCSVZip { get; set; }
        public bool CreateCCSVZip { get; set; }
        public bool CreateTSVZip { get; set; }

        public string PDFFileName { get; set; }
        public string CSVFileName { get; set; }
        public string CCSVFileName { get; set; }

        //Below 3 properties (HTMLFileName,XLSXFileName,TSVFileName) added by Shravan 7-Dec-18
        public string HTMLFileName { get; set; }
        public string XLSXFileName { get; set; }
        public string XXLSXFileName { get; set; }
        public string TSVFileName { get; set; }
        public string CSVZipFileName { get; set; }
        public string CCSVZipFileName { get; set; }
        public string TSVZipFileName { get; set; }

        public bool SummaryOnly { get; set; }
        public string PrintLayout { get; set; }
        public string PaperSize { get; set; }
        public ReportFilterGraph Filters { get; set; }
        public ReportFilterGraph SelectedFilters { get; set; }
        public int RoleId { get; set; }
        public int UserId { get; set; }
        public ReportType Type { get; set; }
        public int GUID { get; set; }
        public bool ExcludeReportParameters { get; set; }
        //public PrintLayout PrintLayout { get; set; }
        //public PaperSize PaperSize { get; set; }

        [Transaction]
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public ISaveResult Save(IReportRepository reportRepository, int companyId, int roleId, int userId)
        {
            var validator = new BatchReportEntryValidator();
            var validation = validator.Validate(this);
            if (validation.IsValid)
                return reportRepository.SaveBatchReportEntry(companyId, roleId, userId, this);

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validation);
        }
    }
}
