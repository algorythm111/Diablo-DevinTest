using System.Collections.Generic;
using EM.BusinessLogic.Accounting.ValuationAssumptions;

namespace EM.BusinessLogic.Reports
{
    public class ReportOptions
    {
        public List<ReportFrequency> Frequencies { get; set; }
        public List<ReportAudience> Audiences { get; set; }
        public List<ReportSubcategory> Subcategories { get; set; }
        public List<FiscalPeriod> FiscalPeriods { get; set; } //<- fiscal period for filling report dates

        public List<string> Types { get; set; } //TODO - this is a hack and doesn't actually work until we get 'type' clarification from Brad

        public ReportOptions()
        {
            Frequencies = new List<ReportFrequency>();
            Audiences = new List<ReportAudience>();
            Subcategories = new List<ReportSubcategory>();
            FiscalPeriods = new List<FiscalPeriod>();
            Types = new List<string>(); //TODO - this is a hack and doesn't actually work until we get 'type' clarification from Brad
        }
    }
}
