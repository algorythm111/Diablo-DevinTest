namespace EM.BusinessLogic.LongShares
{
    public class CreateLotRequest
    {
        public int CompanyId { get; set; }
        public int EquityHolderId { get; set; }
        public int SourceId { get; set; }
        public string SourceEvent { get; set; }
    }
}
