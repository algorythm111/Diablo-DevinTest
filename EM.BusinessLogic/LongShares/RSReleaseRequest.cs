namespace EM.BusinessLogic.LongShares
{
    public class RSReleaseRequest
    {
        public int LotId { get; set; }
        public decimal Amount { get; set; }
        public string AmountType { get; set; }
    }
}
