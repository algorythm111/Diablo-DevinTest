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
                var subParts = TaxGroups.Count > 0
                    ? TaxGroups.Select(x => x.Value)
                    : new[] { City, District, StateOrProvince, Country };

                var parts = new[]
                {
                    Name,
                    string.Join(", ", subParts.Where(x => !string.IsNullOrWhiteSpace(x)))
                };

                return string.Join(" - ", parts.Where(x => !string.IsNullOrWhiteSpace(x)));
            }
        }
    }
}
