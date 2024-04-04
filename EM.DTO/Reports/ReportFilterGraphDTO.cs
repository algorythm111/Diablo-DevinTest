using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class ReportFilterGraphDTO
    {
        public bool IsSummary { get; set; }
        public string ReportCode { get; set; }
        public bool IsBirtReport { get; set; }
        public bool IsCustomBirt { get; set; }
        public bool UseLegacyReport { get; set; }
        public bool IncludeCSV { get; set; }
        public bool IncludeCCSV { get; set; }
        public bool IncludeHTML { get; set; }
        public bool IncludeXLSX { get; set; }
        public bool IncludeTXT { get; set; }
        public bool EmailOnComplete { get; set; }
        public string EmailAddress { get; set; }
        public bool IsHideFormulasInExcel { get; set; }
        public bool IsCapTableAnalytics { get; set; }
        public bool RemoveParametersOnReport { get; set; }
        public bool ShowParametersOnReports { get; set; }

        public List<ReportFilterDTO> Filters { get; set; }

        public ReportFilterGraphDTO()
        {
            Filters = new List<ReportFilterDTO>();
        }
    }
}
