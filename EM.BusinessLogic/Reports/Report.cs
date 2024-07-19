using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Reports.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Reports
{
    public class Report 
    {
        public string ReportCode { get; set; }
        public string Category { get; set; }
        public int? CategoryId { get; set; }
        public string SubCategory { get; set; }
        public int? SubCategoryId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string CurrencySymbol { get; set; }

        public string ReportType { get; set; }
        public ReportingType Type { get; set; }
        public string ReportDateRangeType { get; set; }
        public string ReportFromDate { get; set; }
        public string ReportToDate { get; set; }
        public Guid GUID { get; set; }
        public DeploymentContext DeployContext { get; set; }
        public RoleEnum Role { get; set; }
        public int UserId { get; set; }
        public int RequesterCompanyId { get; set; }
        public BatchReport Batch { get; set; }
        public int ProcessingOrder { get; set; }
        public string PrintLayout { get; set; }
        
        public List<AwardType> AwardTypes { get; set; }
        public List<ReportAudience> Audiences { get; set; } // informational only
        public List<ReportFrequency> Frequencies { get; set; } // informational only
        public string StoredProcedureName { get; set; }
        public string TempTable { get; set; }
        public bool SuppressAutomaticPageBreaks { get; set; }
        public bool CompanySpecific { get; set; }
        public int? CompanyId { get; set; }
        public bool StandardReport { get; set; }
        public ReportSource ReportSource { get; set; }
        public bool RequiresFairValueCaching { get; set; } // column COMPUTEFVEXPFLAG = F
        private bool _requiresExpenseCaching;

        public string ReportParametersOnCsv { get; set; }
        public bool ShowParametersOnReports { get; set; }
        public bool IncludeColumnTitles { get; set; }
        public bool RequiresExclusion { get; set; }
        public List<string> ExcludedColumns { get; set; }
        public bool CapAnalyticsRelativeFlag { get; set; }

        public bool RequiresExpenseCaching // column COMPUTEFVEXPFLAG = FE
        {
            get
            {
                return _requiresExpenseCaching;
            }
            set
            {
                if (value)
                {
                    RequiresFairValueCaching = true;
                }
                _requiresExpenseCaching = value;
            }
        }

        public bool IsCsv { get; set; }
        public bool IsCcsv { get; set; }
        public bool IsPdf { get; set; }

        public bool IsHtml { get; set; }
        public bool IsXlsx { get; set; }
        public bool IsXXlsx { get; set; }
        public bool IsTsv { get; set; }
        public bool IsCsvZip { get; set; }
        public bool IsCcsvZip { get; set; }
        public bool IsTsvZip { get; set; }

        public bool IsSummary { get; set; }
        public bool ExcludeReportParameters { get; set; }
        public string CsvFileName { get; set; }
        public string CcsvFileName { get; set; }
        public string PdfFileName { get; set; }
        public string TxtFileName { get; set; }
        //Below 3 properties (HtmlFileName,XlsxFileName,TsvFileName) added by Shravan 7-Dec-18
        public string HtmlFileName { get; set; }
        public string XlsxFileName { get; set; }

        public string XXlsxFileName { get; set; }
        public string TsvFileName { get; set; }
        public string CsvZipFileName { get; set; }
        public string CcsvZipFileName { get; set; }
        public string TsvZipFileName { get; set; }

        public string SessionId { get; set; }
        public bool IsBirtReport { get; set; }
        public bool IsCustomBirt { get; set; }
        public bool IsInteractive { get; set; }
        public bool EnableCsvFlag { get; set; }
        public bool EnableTxtFlag { get; set; }

        //Below 3 properties (EnableHtmlFlag,EnableXlsxFlag,EnableTsvFlag) added by Shravan 7-Dec-18
        public bool EnableHtmlFlag { get; set; }
        public bool EnableXlsxFlag { get; set; }
        public bool EnableTsvFlag { get; set; }

        public bool IsFavorite { get; set; }
        public bool IsHideFormulasInExcel { get; set; }
        public bool IsReportBatchable { get; set; }

        // Placeholder for order string when building up the sql
        public string ReportOrderBy { get; set; } = "";

        //Added by Shravan 20-Sep-18
        public string InteractiveData { get; set; }
        public bool IsCustomizable { get; set; }
        public bool HasReportURL { get; set; }
        public string ReportOrigin { get; set; }
        public string SymphonyReportId { get; set; }

        public Report()
        {
            EnableCsvFlag = true;
            EnableTxtFlag = true;
            EnableHtmlFlag = true;
            EnableXlsxFlag = true;
            EnableTsvFlag = true;
            AwardTypes = new List<AwardType>();
            Audiences = new List<ReportAudience>();
            Frequencies = new List<ReportFrequency>();
            ExcludedColumns = new List<string>();
      
        }

        public Report(int roleId, int userId, string reportCode, int companyId, bool isSummary,
            ReportType reportType, bool isCustomBirt, bool isBirtReport, string reportFormat)
        {
            CompanyId = companyId;
            //RequesterCompanyId = companyId; //?
            ReportCode = reportCode;
            Role = (RoleEnum)roleId;
            UserId = userId;
            GUID = Guid.NewGuid();
            ReportType = !string.IsNullOrEmpty(reportFormat) ? reportFormat : "html";
            Type = reportType == Enums.ReportType.HandsFree ? ReportingType.HandsFree : ReportingType.Online;
            IsSummary = isSummary;
            IsCustomBirt = isCustomBirt;
            IsBirtReport = isBirtReport;
        }

        // not using base entity as the ID is a string (report code)
        public bool IsValid { get; set; }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new ReportValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
