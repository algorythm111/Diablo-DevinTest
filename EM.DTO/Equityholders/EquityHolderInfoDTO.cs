using System;
using System.Collections.Generic;

namespace EM.DTO.Equityholders
{
    public class EquityHolderInfoDTO
    {
        [MaskAttribute(PropertyName = MaskableProperty.SecurityOwnerGroup)]
        public string SecurityHolderGroup { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.SecurityOwnerGroupAsOfDate)]
        public DateTime SecurityHolderGroupAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.SecurityOwnerCategory)]
        public string SecurityHolderCategory { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.SecurityOwnerCategoryAsOfDate)]
        public DateTime SecurityHolderCategoryAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.AnnualSalary)]
        public decimal AnnualSalary { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.AnnualSalaryAsOfDate)]
        public DateTime AnnualSalaryAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.CompensationSource)]
        public string CompensationSource { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.CompensationSourceAsOfDate)]
        public DateTime CompensationSourceAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Citizenship)]
        public string Citizenship { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.CitizenshipAsOfDate)]
        public DateTime CitizenshipAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ExerciseTaxTreatment)]
        public string ExerciseTaxTreatment { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ExerciseTaxTreatmentAsOfDate)]
        public DateTime ExerciseTaxTreatmentAsOf { get; set; }

        [MaskAttribute(PropertyName = MaskableProperty.TaxGroup)]
        public string TaxGroup { get; set; }
        public DateTime TaxGroupAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ExpatriateTaxStatus)]
        public string ExpatriateTaxStatus { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ExpatriateTaxStatusAsOfDate)]
        public DateTime ExpatriateTaxStatusAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeCountry)]
        public string HomeCountry { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeCountryAsOfDate)]
        public DateTime HomeCountryAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HostCountry)]
        public string HostCountry { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HostCountryAsOfDate)]
        public DateTime HostCountryAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Is10b51)]
        public bool Is10b51 { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Is10b51AsOfDate)]
        public DateTime Is10b51AsOf { get; set; }

        [MaskAttribute(PropertyName = MaskableProperty.IsMobileTaxGroup)]
        public bool IsMobileTaxGroup { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.IsMobileTaxGroupAsOfDate)]
        public DateTime IsMobileTaxGroupAsOf { get; set; }

        [MaskAttribute(PropertyName = MaskableProperty.ExcludeFICATax)]
        public bool ExcludeFICATax { get; set; }
        
        [MaskAttribute(PropertyName = MaskableProperty.AwardTypes)]

        public List<string> AwardTypes { get; set; }
    }
}
