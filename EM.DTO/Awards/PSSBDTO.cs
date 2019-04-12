namespace EM.DTO.Awards
{
    public class PSSBDTO : PerformanceRestrictedAwardDTO
    {
        public override string AwardType => "PSSB"; // enum
        public decimal Dividend { get; set; }
    }
}
