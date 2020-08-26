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
        public string ExpatriateTaxStatus { get; set; }
        public DateTime ExpatriateTaxStatusAsOf { get; set; }
        public string HomeCountry { get; set; }
        public DateTime HomeCountryAsOf { get; set; }
        public string HostCountry { get; set; }
        public DateTime HostCountryAsOf { get; set; }
        public bool Is10b51 { get; set; }
        public DateTime Is10b51AsOf { get; set; }

        public List<DateTime> GetUniqueAsOfDates()
        {
            List<DateTime> asOfDates = new List<DateTime>();

            if (!asOfDates.Contains(AnnualSalaryAsOf.Date)) asOfDates.Add(AnnualSalaryAsOf.Date);
            if (!asOfDates.Contains(CompensationSourceAsOf.Date)) asOfDates.Add(CompensationSourceAsOf.Date);
            if (!asOfDates.Contains(CitizenshipAsOf.Date)) asOfDates.Add(CitizenshipAsOf.Date);
            if (!asOfDates.Contains(ExerciseTaxTreatmentAsOf.Date)) asOfDates.Add(ExerciseTaxTreatmentAsOf.Date);
            if (!asOfDates.Contains(ExpatriateTaxStatusAsOf.Date)) asOfDates.Add(ExpatriateTaxStatusAsOf.Date);
            if (!asOfDates.Contains(HomeCountryAsOf.Date)) asOfDates.Add(HomeCountryAsOf.Date);
            if (!asOfDates.Contains(HostCountryAsOf.Date)) asOfDates.Add(HostCountryAsOf.Date);
            if (!asOfDates.Contains(Is10b51AsOf.Date)) asOfDates.Add(Is10b51AsOf.Date);

            var badDates = asOfDates.Where(x => x.Year < 1900).ToList();
            asOfDates.RemoveAll(x => badDates.Contains(x));
            if (asOfDates.Count == 0)
            {
                asOfDates.Add(DateTime.Now.Date);
            }

            return asOfDates;
        }
    }
}
