namespace EM.DTO.Companies
{
    public class CompanyBrokerFeesDTO
    {
        public int BrokerFeeId { get; set; }
        public string Description { get; set; }
        public decimal FeeAmount { get; set; }
        public bool ChargeParticipant { get; set; }
        public bool AppliesToSameDaySale { get; set; }
        public bool AppliesToNonSameDaySale { get; set; }
    }
}
