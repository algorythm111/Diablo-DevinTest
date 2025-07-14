using System;
using System.Collections.Generic;
using System.Linq;
using EM.DTO.Lookup;

namespace EM.DTO.Taxes
{
    public class TaxItemDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool DefaultTaxItem { get; set; }
        public bool DefaultTaxResidualItem { get; set; }
        public bool IsFICAMedicare { get; set; }
        public string Country { get; set; } // lookup
        public string StateOrProvince { get; set; } // lookup
        public string District { get; set; } // lookup
        public string City { get; set; }
        public string RoundingRule { get; set; } // enum
        public string ApplyTo { get; set; } //enum
        public int Precision { get; set; }
        public decimal? MinAnnualSupplementalCompensation { get; set; }
        public decimal? MaxAnnualSupplementalCompensation { get; set; }
        public List<TaxItemRateDTO> TaxItemRates { get; set; } = new List<TaxItemRateDTO>();
        public DateTime? TaxItemEffectiveDate { get; set; }
        public string MostRecentRateOrAmount { get; set; }
        public string WithholdingSalaryLimit { get; set; }
        public decimal? BrokerJurisdictionId { get; set; }
        public string TaxType { get; set; }
        public string IsoCurrencyCode { get; set; }
        public List<LookupValueDTO> TaxGroups { get; set; } = new List<LookupValueDTO>();

        public string NameForTransactionTypes
        {
            get
            {
                var sub = new List<string>();

                if (TaxGroups.Count > 0)
                {
                    sub.AddRange(TaxGroups.Select(x => x.Value));
                }
                else
                {
                    sub.Add(City);
                    sub.Add(District);
                    sub.Add(StateOrProvince);
                    sub.Add(Country);
                }

                return sub.Any() ? Name + " - " + string.Join(", ", sub.Where(x => !string.IsNullOrWhiteSpace(x))) : Name;
            }
        }
    }
}
