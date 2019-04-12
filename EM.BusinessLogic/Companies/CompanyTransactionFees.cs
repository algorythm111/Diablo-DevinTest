using EM.BusinessLogic.Companies.Enums;

namespace EM.BusinessLogic.Companies
{
    public class CompanyBrokerFees
    {
        public int BrokerFeeId { get; set; }
        public FeeDescription Description { get; set; }
        public decimal FeeAmount { get; set; }
        public bool ChargeParticipant { get; set; }
        public bool AppliesToSameDaySale { get; set; }
        public bool AppliesToNonSameDaySale { get; set; }
    }
}
