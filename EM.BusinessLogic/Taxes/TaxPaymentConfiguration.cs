using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.DTO.Plans.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.Taxes
{
    public class TaxPaymentConfiguration
    {
        public bool PlanSecurityHasBlackout { get; set; }
        public AwardType AwardType { get; set; }
        public string TaxEvent { get; set; }
        public TaxPaymentMethod DefaultTaxPaymentMethod { get; set; }
        public TaxPaymentMethod DefaultTaxPaymentMethodDuringBlackout { get; set; }
        public List<TaxPaymentMethod> TaxPaymentElectionChoices { get; set; }
        public bool ParticipantTaxPaymentElectionPermitted { get; set; }
        public int OpenElectionDaysBeforeTaxEvent { get; set; }
        public int CloseElectionDaysBeforeTaxEvent { get; set; }
        public PiuVestingType PiuVestingType { get; set; }
        public SharesDistribution? SharesDistribution { get; set; }
        public List<TaxItem> WHTCShareTaxItems { get; set; }
        public List<TaxItem> TaxItems { get; set; }

        public TaxPaymentConfiguration()
        {
            TaxPaymentElectionChoices = new List<TaxPaymentMethod>();
            WHTCShareTaxItems = new List<TaxItem>();
            TaxItems = new List<TaxItem>();
        }
    }
}
