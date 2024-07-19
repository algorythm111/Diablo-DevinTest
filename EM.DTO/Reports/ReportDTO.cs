using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class ReportDTO
    {
        public string ReportCode { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string CurrencySymbol { get; set; }
        public List<string> AwardTypes { get; set; } // enums
        public List<ReportAudienceDTO> Audiences { get; set; }
        public List<ReportFrequencyDTO> Frequencies { get; set; }
        public string CsvFileName { get; set; }
        public string CcsvFileName { get; set; }
        public string StoredProcedureName { get; set; }
        public string TempTable { get; set; }
        public bool CompanySpecific { get; set; }
        public int? CompanyId { get; set; }
        public string ReportFromDate { get; set; }
        public string ReportToDate { get; set; }
        public bool StandardReport { get; set; }
        public string ReportSource { get; set; } // enum
        public bool RequiresFairValueCaching { get; set; } 
        public bool RequiresExpenseCaching { get; set; }
        public bool EnableCsvFlag { get; set; }
        public bool EnableCcsvFlag { get; set; }
        public bool EnableTxtFlag { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsHideFormulasInExcel { get; set; }
        public bool IsBirtReport { get; set; }
        public bool IsCustomBirt { get; set; }
        public bool IsInteractive { get; set; }
        public string PrintLayout { get; set; }
        public bool IsReportBatchable { get; set; }
        public bool IsCustomizable { get; set; }
        public bool HasReportURL { get; set; }
        public string ReportOrigin { get; set; }
        public int UserId { get; set; }
        public int Role { get; set; }

        public bool IsCsv { get; set; }
        public bool IsCcsv { get; set; }
        public bool IsPdf { get; set; }
        public bool IsSummary { get; set; }
        public string PdfFileName { get; set; }
        public string TxtFileName { get; set; }
        public bool ExcludeReportParameters { get; set; }
        public bool ShowParametersOnReports { get; set; }
        public string SymphonyReportId { get; set; }

        public ReportDTO()
        {
            AwardTypes = new List<string>();
            Audiences = new List<ReportAudienceDTO>();
            Frequencies = new List<ReportFrequencyDTO>();
        }
    }


   
}
