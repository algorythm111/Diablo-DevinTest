using EM.DTO.Plans.Enums;
using System.Collections.Generic;

namespace EM.DTO.Taxes
{
    public class TaxPaymentConfigurationDTO
    {
        public bool PlanSecurityHasBlackout { get; set; }
        public string AwardType { get; set; } // enum
        public string TaxEvent { get; set; }
        public string DefaultTaxPaymentMethod { get; set; } // enum
        public string DefaultTaxPaymentMethodDuringBlackout { get; set; } // enum
        public List<string> TaxPaymentElectionChoices { get; set; } // enum
        public bool ParticipantTaxPaymentElectionPermitted { get; set; }
        public int OpenElectionDaysBeforeTaxEvent { get; set; }
        public int CloseElectionDaysBeforeTaxEvent { get; set; }
        public string PiuVestingType { get; set; } // enum
        public SharesDistribution? SharesDistribution { get; set; }
        public List<TaxItemDTO> WHTCShareTaxItems { get; set; }
        public List<TaxItemDTO> TaxItems { get; set; }
        public TaxPaymentConfigurationDTO()
        {
            TaxPaymentElectionChoices = new List<string>();
            WHTCShareTaxItems = new List<TaxItemDTO>();
            TaxItems = new List<TaxItemDTO>();
        }
    }
}
