using System.Collections.Generic;

namespace EM.BusinessLogic.Communications
{
    public class GrantPackageCodeOption
    {
        public GrantPackageCodeOption()
        {
            GrantPackageCodes = new Dictionary<int, string>();
        }
        public Dictionary<int, string> GrantPackageCodes { get; set; }
    }
}