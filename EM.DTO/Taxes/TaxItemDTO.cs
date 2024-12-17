using System;
using System.Collections.Generic;
using EM.DTO.Lookup;

namespace EM.DTO.Taxes
{
    public class TaxItemDTO 
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool DefaultTaxItem { get; set; }
        public bool IsFICAMedicare { get; set; }
        public string Country { get; set; }
        public string StateOrProvince { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string RoundingRule { get; set; } // enum
        public string ApplyTo { get; set; } //enum
        public int Precision { get; set; }
        public decimal? MinAnnualSupplementalCompensation { get; set; }
        public decimal? MaxAnnualSupplementalCompensation { get; set; }
        public List<TaxItemRateDTO> TaxItemRates { get; set; }
        public string NameForTransactionTypes => GetNameForTransactionType();
        public DateTime? TaxItemEffectiveDate { get; set; }
        public string MostRecentRateOrAmount { get; set; }
        public string WithholdingSalaryLimit { get; set; }
        public decimal? BrokerJurisdictionId { get; set; }
        public string IsoCurrencyCode { get; set; }
        public IList<LookupValueDTO> TaxGroups { get; set; }

        public TaxItemDTO()
        {
            TaxItemRates = new List<TaxItemRateDTO>();
        }

        private string GetNameForTransactionType()
        {
            return Name + " - " + ShouldAppendToString(City) + ShouldAppendToString(District) + ShouldAppendToString(StateOrProvince) +
                       ShouldAppendToString(Country, false);
        }

        private string ShouldAppendToString(string toAppend, bool appendComma = true)
        {
            return string.IsNullOrEmpty(toAppend) ? string.Empty : toAppend.Trim() + (appendComma ? ", " : String.Empty);
        }
    }
}
