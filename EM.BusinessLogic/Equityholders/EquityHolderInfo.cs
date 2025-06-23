using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderInfo 
    {
        public string SecurityHolderGroup { get; set; }
        public DateTime SecurityHolderGroupAsOf { get; set; }
        public string SecurityHolderCategory { get; set; }
        public DateTime SecurityHolderCategoryAsOf { get; set; }
        public decimal AnnualSalary { get; set; }
        public DateTime AnnualSalaryAsOf { get; set; }
        public string CompensationSource { get; set; }
        public DateTime CompensationSourceAsOf { get; set; }
        public string Citizenship { get; set; }
        public DateTime CitizenshipAsOf { get; set; }
        public string ExerciseTaxTreatment { get; set; }
        public DateTime ExerciseTaxTreatmentAsOf { get; set; }
        public string TaxGroup { get; set; }
        public DateTime TaxGroupAsOf { get; set; }
        public string ExpatriateTaxStatus { get; set; }
        public DateTime ExpatriateTaxStatusAsOf { get; set; }
        public string HomeCountry { get; set; }
        public DateTime HomeCountryAsOf { get; set; }
        public string HostCountry { get; set; }
        public DateTime HostCountryAsOf { get; set; }
        public bool Is10b51 { get; set; }
        public DateTime Is10b51AsOf { get; set; }
        public bool IsMobileTaxGroup { get; set; }
        public DateTime IsMobileTaxGroupAsOf { get; set; }

        public bool ExcludeFICATax { get; set; }
        public List<string> AwardTypes { get; set; }


    }
}
