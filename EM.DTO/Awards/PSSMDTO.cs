namespace EM.DTO.Awards
{
    public class PSSMDTO : PerformanceRestrictedAwardDTO
    {
        public override string AwardType => "PSSM"; // enum
        public decimal Dividend { get; set; }
    }
}
