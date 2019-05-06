namespace EM.BusinessLogic.Communications
{
    public class GrantPackageAwardCount
    {
        public int NumberOfOptions { get; set; }
        public int NumberOfAwards { get; set; }
        public int NumberOfSeedCapitalIssuances { get; set; }
        public bool GrantPackageAccepted => NumberOfOptions + NumberOfAwards > 0;
    }
}