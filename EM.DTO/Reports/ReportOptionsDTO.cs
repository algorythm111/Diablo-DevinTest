using System.Collections.Generic;
using EM.DTO.Accounting.ValuationAssumptions;

namespace EM.DTO.Reports
{
    public class ReportOptionsDTO
    {
        public List<ReportFrequencyDTO> Frequencies { get; set; } // enums
        public List<ReportAudienceDTO> Audiences { get; set; }
        public List<ReportSubcategoryDTO> Subcategories { get; set; }
        public List<FiscalPeriodDTO> FiscalPeriods { get; set; } //<- fiscal period for filling report dates

        public List<string> Types { get; set; } //TODO - this is a hack and doesn't actually work until we get 'type' clarification from Brad

        public ReportOptionsDTO()
        {
            Frequencies = new List<ReportFrequencyDTO>();
            Audiences = new List<ReportAudienceDTO>();
            Subcategories = new List<ReportSubcategoryDTO>();
            FiscalPeriods = new List<FiscalPeriodDTO>();
            Types = new List<string>(); //TODO - this is a hack and doesn't actually work until we get 'type' clarification from Brad
        }
    }
}
