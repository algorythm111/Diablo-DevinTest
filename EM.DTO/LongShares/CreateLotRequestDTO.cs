namespace EM.DTO.LongShares
{
    public class CreateLotRequestDTO
    {
        public int CompanyId { get; set; }
        public int EquityHolderId { get; set; }
        public int SourceId { get; set; }
        public string SourceEvent { get; set; }
    }
}
