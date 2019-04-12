namespace EM.DTO.Brokers
{
    public class BrokerDTO
    {
        public int Id { get; set; }

        public int CorporateBrokerageId { get; set; }
        public string CorporateOrBranchFlag { get; set; }
        public string CentralRegistrationDepositNBR { get; set; }
        public int MPIDNumber { get; set; }
        public int DTCNumber { get; set; }
        public int BranchNumber { get; set; }
        public string FixProtocol { get; set; }
        public string FixTransactionFeePaidAsi { get; set; }
        public bool TransactedToSettled { get; set; }
        public bool PendingToTransactedFMV { get; set; }
        public bool PartialFillsAutoSplit { get; set; }
    }
}
