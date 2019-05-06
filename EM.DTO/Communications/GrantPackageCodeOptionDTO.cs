using System.Collections.Generic;

namespace EM.DTO.Communications
{
    public class GrantPackageCodeOptionDTO
    {
        public GrantPackageCodeOptionDTO()
        {
            GrantPackageCodes = new Dictionary<int, string>();
        }
        public Dictionary<int, string> GrantPackageCodes { get; set; }
    }

    public class GrantPackageAwardCountDTO
    {
        public int NumberOfOptions { get; set; }
        public int NumberOfAwards { get; set; }
        public int NumberOfSeedCapitalIssuances { get; set; }
        public bool GrantPackageAccepted { get; set; }
    }

    public class GrantPackageDTO
    {
        public List<DocumentDTO> Documents { get; set; }
        public GrantPackageAwardCountDTO GrantPackageAwardCount { get; set; }
    }
}