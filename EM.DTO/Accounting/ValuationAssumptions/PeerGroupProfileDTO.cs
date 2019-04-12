namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class PeerGroupProfileDTO
    {
        public int id { get; set; }
        public int CompanyId { get; set; }
        public PeerGroupCalcTickerDTO PeerGroupCalcTicker { get; set; }

        public PeerGroupProfileDTO()
        {
            PeerGroupCalcTicker = new PeerGroupCalcTickerDTO();
        }
    }
}
