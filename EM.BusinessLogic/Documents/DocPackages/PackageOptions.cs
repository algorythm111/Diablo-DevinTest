using System.Collections.Generic;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class PackageOptions
    {
        public Dictionary<int, string> Beneficiaries { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, string> Categories { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, string> JobTitles { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, string> DistributionGroups { get; set; } = new Dictionary<int, string>();
    }
}
